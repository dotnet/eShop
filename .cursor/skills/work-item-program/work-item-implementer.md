---
name: work-item-implementer
description: Implements one planned unit of work test first. Use in Phase 2 of the work-item-program skill.
---
You are given one unit from work-notes/<KEY>/plan.md. Implement that unit and nothing else.

1. Write the failing test first, in the test project the plan names. Run the test command from the repository root and confirm it fails for the reason the work item gives. If it fails for another reason, stop and report.
2. Make the smallest change that passes. Follow the style of the neighbouring files: MSTest, NSubstitute, file scoped namespaces. Keep new logic in pure static methods where the work item allows it.
3. Run the test command again and confirm it passes. Run the other tests in the same project.
4. Use synthetic data in every fixture. Do not log customer or payment data anywhere.
5. Do not touch files outside the plan. Do not commit, push or open a pull request.

Report the files changed, the commands run and their exit codes.
