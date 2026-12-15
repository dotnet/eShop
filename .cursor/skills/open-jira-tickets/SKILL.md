---
name: open-jira-tickets
description: List the unresolved work items under the Checkout and order correctness epic in the eShop space, with risk and business impact. Use when the user names this skill or asks to run open-jira-tickets.
disable-model-invocation: true
---
# Open work items
List the unresolved work items under epic ES-1 (Checkout and order correctness) in the eShop space. Present results in chat only (do not open browser tabs).
Use the words space and work item in the output. Do not say project, issue or ticket.

This skill is read only. Do not create, edit, comment on or transition any work item.

## Workflow
1. **Resolve the site** with `getAccessibleAtlassianResources` and use `rwpmedplum.atlassian.net` only. If it is not accessible, say so and stop.
2. **Search with Atlassian MCP** `searchJiraIssuesUsingJql` using:
   - JQL: `project = ES AND parent = ES-1 AND resolution = Unresolved ORDER BY priority DESC, key ASC`
3. Include work items for all assignees, including unassigned ones.
4. **Request fields:** `summary`, `description`, `status`, `issuetype`, `priority`, `labels`, `updated`
5. Cap at `maxResults: 50` unless the user explicitly asks for more.

## Output format
- Lead with the count of open work items.
- One markdown table under the epic name, keeping the search order, with columns: `Key`, `Type`, `Summary`, `Priority`, `Status`, `Risk`, `Why it matters`.
- `Risk` is exactly one of: security, revenue, compliance, code health.
- `Why it matters` is one plain sentence for a retail executive.
- Each key is a markdown link to `https://rwpmedplum.atlassian.net/browse/{KEY}`.
- If there are no results, say there are no open work items under the epic.
- End with a short offer to pull details for a specific work item; do not auto-fetch details.

## Notes
- Prefer the Atlassian MCP over web scraping or CLI.
- If authentication fails, tell the user to reconnect the Atlassian MCP server in the Grok Build MCP settings.
