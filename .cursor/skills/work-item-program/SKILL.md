---
name: work-item-program
description: Runs the work-item program for one ES Jira work item by launching a separate agent for planning, a separate agent for preflight validation, a separate agent for implementation, and a separate agent for postflight validation. Use when the user names work-item-program or asks to run the work-item program.
disable-model-invocation: true
---

# Work item program

Run this program for one work item key in the ES space. If the key is missing, ask for it and stop.

You coordinate the program. Do not plan, implement, or validate the work item in this context. Each phase runs on its own agent, with a fresh context.

Launch these project agents by name:

- `work-item-planner` for Phase 1 planning
- `compliance-validator` for Phase 1 preflight, and again as a new agent for Phase 3 postflight
- `work-item-implementer` for Phase 2

On a surface with `CreateAgent`, launch each phase with `CreateAgent` and `wait: true`, and do not pass `machine`. The two cannot be combined. A waited agent runs on this machine, so later phases see the same working tree, including uncommitted changes, and its result comes back to you before the next phase starts. Tell that worker to follow the matching agent file under `.cursor/agents/`. Never launch a phase agent without waiting for it.

On a surface with a Task or subagent tool, launch the named project agent through that tool, one agent per phase.

If no independent agent can be launched, stop and report that. Do not do the phase yourself.

Give each launched agent only what that phase needs:

- The work item key
- The path of its instruction file
- `.cursor/rules/secrets-and-logging.mdc`
- `.cursor/rules/customer-and-payment-data.mdc`
- The phase inputs listed below

Do not give the postflight validator the implementer's report, and do not give any phase agent the coordinator's own conclusions.

Work from the repository root. The work item names the files and the test project.

If the work item names a branch, tell the planner to inspect that branch when it exists. If the named branch does not exist, the planner should say so and inspect the current checkout.

Before launching the planner, say which branch and short commit will be planned against, including when the work item names no branch.

## Phase 1: Plan

Planning stays read-only. The planner and the preflight validator must not edit code, create files, or write to Jira.

1. Launch `work-item-planner` with the work item key. Wait for its result.
2. If the planner reports that the work item is already satisfied on main, say so first and stop.
3. If the work item contradicts the code, or asks for a Jira comment instead of a code change, report that and stop for a decision.
4. Launch a new `compliance-validator` agent in preflight mode. Give it the proposed unit from the planner result, and not a request to implement anything. Wait for its findings.
5. Present the planner result and the preflight findings, then stop for approval.

After approval, write the approved unit, the planner result, and the preflight findings to `work-notes/<KEY>/plan.md`. Do not put customer names, user ids, email addresses, street addresses or payment details in that file. Describe a reported problem by type and position.

## Phase 2: Implement

Start only after the plan is approved and `work-notes/<KEY>/plan.md` exists.

Launch `work-item-implementer` with the work item key and the path `work-notes/<KEY>/plan.md`. Wait for it to finish. It must not commit, push, or open a pull request.

## Phase 3: Validate

Launch a new `compliance-validator` agent in postflight mode. Give it the work item key, the path `work-notes/<KEY>/plan.md`, and the approved test command. Do not give it the implementer's report. Wait for its verdict.

Return the validator verdict: ship, do not ship, or inconclusive.

- ship: report the verdict and point to `work-notes/<KEY>/validate.md`. Stop. Do not commit, push, open a pull request, or write to Jira unless the user asks.
- do not ship: launch a new `work-item-implementer` only for the failed checks, still limited to the planned unit, then launch a new postflight `compliance-validator`. Stop after three failed correction attempts and report where the work stands.
- inconclusive: report the missing evidence and stop.

## Stop conditions

Stop and report when the key is missing, the named file cannot be read, a launched agent reports that the failing test fails for a reason other than the one the work item gives, a launched agent would touch files outside the approved plan, or an independent agent cannot be launched.
