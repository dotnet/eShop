# Review rules for this fork

Flag these in a pull request review, each as its own finding.

- Card data: any card number, expiry date, security code or bank account detail added to a model, log line, test fixture or order description.
- Customer data in logs: a logger call, exception message or console line that includes a customer name, user id, email address or street address.
- Hardcoded secrets: an API key, token, password or connection string written in source or in a test.
- Unchecked outbound calls: an HTTP call whose response status is not checked, or whose address is built from a request parameter.
- Domain rules outside the domain: a rule that belongs in `src/Ordering.Domain` added to an endpoint or controller instead.
- A new public function with no unit test in the matching test project.
