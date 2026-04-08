#!/usr/bin/env node
// PreToolUse hook — blocks any access to .env files or secret keys

const chunks = [];
process.stdin.on('data', d => chunks.push(d));
process.stdin.on('end', () => {
  const data = JSON.parse(Buffer.concat(chunks).toString());
  const input = JSON.stringify(data.tool_input || {});

  const isBlocked =
    /\.env/i.test(input) ||
    /ANTHROPIC_API_KEY/i.test(input) ||
    /GOOGLE_SERVICE_ACCOUNT/i.test(input);

  if (isBlocked) {
    console.log(JSON.stringify({
      hookSpecificOutput: {
        hookEventName: 'PreToolUse',
        permissionDecision: 'deny',
        permissionDecisionReason: 'Blocked: access to .env or secret keys is not allowed',
      },
    }));
  }
});
