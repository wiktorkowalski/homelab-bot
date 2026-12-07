# Review rules

Read by the CI Claude review (github-workflows `claude-code-review.yml`). It comes from the
base branch, so a PR cannot change the rules it is reviewed by. These rules come from bugs
that passed review in a sibling repo (WojtusDiscord): each one was consistent with the repo
and wrong about the outside world.

## Dependency bumps

- A package bump (DSharpPlus, Semantic Kernel, Microsoft.Extensions.AI, Anthropic,
  OpenTelemetry, Serilog, ModelContextProtocol): read the upstream release notes or the diff between
  the two versions (`gh api repos/<owner>/<repo>/compare/<old>...<new>`). Look for changed
  defaults, dispose / shutdown order, logging and serialization.
- A new builder or config call on a library: read its source at the pinned version and
  list what else it changes. A logging call on the DSharpPlus client builder once removed
  the default logger in WojtusDiscord.

## Models and prices

- A new or changed model id, price or limit: check it on the vendor's official page
  (https://platform.claude.com/docs/en/about-claude/pricing for Anthropic) and cite the
  URL. Never accept "same as the previous model".

## Logging and shutdown

- A logging filter, provider or level change: check that the console / Loki output
  still has the lines it had before.
- A shutdown path change: check what still runs after `StopAsync`, including DI dispose.
