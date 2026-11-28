#!/usr/bin/env bash
# Decides which areas are affected by a change and emits the build/test/package plan.
#
# Dependency rules:
#   Platform changed      -> Platform, Common, Application1, Application2, Application3
#   Common changed        -> Common, Application1, Application2
#   ApplicationN changed  -> ApplicationN
#   anything else (root build files, .github, global.json, ...) -> everything
#   *.md / docs           -> ignored
#
# Inputs (env):
#   EVENT_NAME     github.event_name
#   BASE_SHA       diff base   (PR base sha / push "before" sha)
#   HEAD_SHA       diff head
#   REF            github.ref
#   CHANGED_FILES  optional newline separated list (overrides git diff; for local testing)
#   GITHUB_OUTPUT  where to write outputs (defaults to stdout)
set -euo pipefail

ALL_AREAS=(Platform Common Application1 Application2 Application3)
APPS=(Application1 Application2 Application3)
TEST_OS="ubuntu-latest"
out="${GITHUB_OUTPUT:-/dev/stdout}"

affected=" "   # space separated set (portable: works with bash 3.2 on macOS)
mark() { for a in "$@"; do [[ "$affected" == *" $a "* ]] || affected+="$a "; done; }
is_affected() { [[ "$affected" == *" $1 "* ]]; }
mark_all() { mark "${ALL_AREAS[@]}"; }

full_run=false
case "${EVENT_NAME:-}" in
  workflow_dispatch|schedule) full_run=true ;;
esac
if [[ "${BASE_SHA:-}" =~ ^0+$ || ( -z "${BASE_SHA:-}" && -z "${CHANGED_FILES:-}" ) ]]; then
  full_run=true   # new branch or no base available
fi

if $full_run; then
  echo "Full run (event=${EVENT_NAME:-?})" >&2
  mark_all
else
  files="${CHANGED_FILES:-$(git diff --name-only "$BASE_SHA" "$HEAD_SHA")}"
  echo "Changed files:" >&2; echo "$files" | sed 's/^/  /' >&2
  while IFS= read -r f; do
    [[ -z "$f" ]] && continue
    case "$f" in
      *.md|docs/*)          ;;                                       # documentation only
      Platform/*)           mark Platform Common Application1 Application2 Application3 ;;
      Common/*)             mark Common Application1 Application2 ;;
      Application1/*)       mark Application1 ;;
      Application2/*)       mark Application2 ;;
      Application3/*)       mark Application3 ;;
      *)                    mark_all ;;                              # root build files, workflows, ...
    esac
  done <<< "$files"
fi

# Very slow tests only run on main pushes, nightly and manual runs.
run_slow=false
if [[ "${EVENT_NAME:-}" == "schedule" || "${EVENT_NAME:-}" == "workflow_dispatch" ]] ||
   [[ "${EVENT_NAME:-}" == "push" && "${REF:-}" == "refs/heads/main" ]]; then
  run_slow=true
fi

areas=(); apps=(); matrix_items=()
for a in "${ALL_AREAS[@]}"; do
  is_affected "$a" || continue
  areas+=("$a")
  [[ " ${APPS[*]} " == *" $a "* ]] && apps+=("$a")
  # Test kinds are discovered by project naming convention: <Area>/<Area>.<Kind>/
  for kind in UnitTests IntegrationTests SlowTests; do
    [[ -d "$a/$a.$kind" ]] || continue
    [[ "$kind" == "SlowTests" && "$run_slow" != true ]] && continue
    matrix_items+=("{\"area\":\"$a\",\"kind\":\"$kind\",\"os\":\"$TEST_OS\"}")
  done
done

join() { local IFS="$1"; shift; echo "$*"; }
areas_str=$(join ';' ${areas[@]+"${areas[@]}"})
quoted_apps=(); for a in ${apps[@]+"${apps[@]}"}; do quoted_apps+=("\"$a\""); done
apps_json="[$(join , ${quoted_apps[@]+"${quoted_apps[@]}"})]"
matrix_json="{\"include\":[$(join , ${matrix_items[@]+"${matrix_items[@]}"})]}"
has_work=$([[ ${#areas[@]} -gt 0 ]] && echo true || echo false)

{
  echo "areas=$areas_str"
  echo "apps=$apps_json"
  echo "test_matrix=$matrix_json"
  echo "has_work=$has_work"
  echo "has_tests=$([[ ${#matrix_items[@]} -gt 0 ]] && echo true || echo false)"
} >> "$out"

{
  echo "Affected areas : ${areas_str:-<none>}"
  echo "Apps to package: $apps_json"
  echo "Very slow tests: $run_slow"
} >&2

if [[ -n "${GITHUB_STEP_SUMMARY:-}" ]]; then
  {
    echo "### Change detection"
    echo "| Area | Affected |"; echo "|---|---|"
    for a in "${ALL_AREAS[@]}"; do echo "| $a | $(is_affected "$a" && echo ✅ || echo —) |"; done
    echo; echo "Very slow tests: **$run_slow**"
  } >> "$GITHUB_STEP_SUMMARY"
fi
