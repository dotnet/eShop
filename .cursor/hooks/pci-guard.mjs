// Demo guard: blocks card-number-shaped strings (13 to 19 digits that pass the Luhn check).
// Pattern matching is NOT payment data detection.
let raw = "";
for await (const chunk of process.stdin) raw += chunk;

const input = JSON.parse(raw);
const text = JSON.stringify([input.prompt, input.content, input.tool_input]);

function luhn(digits) {
  let sum = 0;
  let double = false;
  for (let i = digits.length - 1; i >= 0; i--) {
    let d = digits.charCodeAt(i) - 48;
    if (double) {
      d *= 2;
      if (d > 9) d -= 9;
    }
    sum += d;
    double = !double;
  }
  return sum % 10 === 0;
}

const candidates = text.match(/(?<![\d])(?:\d[ -]?){12,18}\d(?![\d])/g) ?? [];
const hit = candidates.some((c) => {
  const digits = c.replace(/[ -]/g, "");
  return digits.length >= 13 && digits.length <= 19 && luhn(digits);
});
const message = "Blocked: text looks like a payment card number. Use a payment token or a made-up value.";

const isPrompt = input.prompt !== undefined;
const out = isPrompt
  ? { continue: !hit, ...(hit && { user_message: message }) }
  : { permission: hit ? "deny" : "allow", ...(hit && { user_message: message }) };
console.log(JSON.stringify(out));
