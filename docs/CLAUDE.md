# CLAUDE.md – website (docs/)

Design decisions and working notes for keeanywhere.de, so work on the website can continue in a new session. Usage of tabs, steps, callouts, changelog pages and the staging setup: *BUILD.md*, section "Website". This file isn't published (`exclude` in *_config.yml*).

## Status: redesign (PR #590, branch `docs-modernize`)

- Worktree: `c:\Daniel privat\ka-docs`. Contains #563 (Linux docs) and #573 (immutable releases). Milestone 2.4.0.
- **Launch before the 2.4.0 release** (decided 2026-12-04): the Google verification for full Google Drive access (#438) needs the new website (branding), and 2.4.0 waits for the verification. Until the release the site announces 2.4.0: "Coming in 2.4.0" on the home page, hints on the install page (Linux, verify). Plugin PR #591 (changelog link to `/changelog/<version>/`) comes with 2.4.0.
- **Before merging** (blockers): donate page with its final content; on daniel-boelts.de (maintainer) the imprint also covers keeanywhere.de and links back with `rel="me"`.
- Every push to the branch deploys https://staging.keeanywhere.de (workflow *docs-staging.yml*, ~2 minutes). The maintainer reviews there and gives feedback in iterations.
- Open:
  - Donate page is a draft for inspiration; the content waits for the maintainer's funding strategy (blocks the merge).
  - Mastodon: `mastodon.url` / `mastodon.creator` in *_config.yml* are still empty (maintainer sets them).
  - On daniel-boelts.de (maintainer): imprint also covers keeanywhere.de, reciprocal `rel="me"` link (blocks the merge).
  - Not done, maintainer decides: privacy section about the website itself, `security.txt`.
  - After merging #582: CHANGELOG 2.4.0 mentions the updated libraries (the home page "Coming in 2.4.0" shows the 2.4.0 introduction).
- Remove this status section when the PR is merged.

## Constraints

- **No third-party resources**: no external scripts, fonts, images, tracking or embeds. The font is self-hosted.
- **Works without JavaScript**: *assets/js/site.js* only adds comfort (theme toggle, tabs, copy buttons, URL cycle in the hero, closing the version dropdown).
- Light and dark mode (automatic, or forced by the toggle: auto → light → dark, stored in localStorage).
- Mobile first, breakpoint 48rem; check 390px width.
- **Old plugin versions** open the changelog on GitHub: `blob/<tag>/CHANGELOG.md` (1.6.0 to 2.4.0-beta.3), `raw.githubusercontent.com/<tag>/CHANGELOG.md` (1.4.0 to 1.5.1), `blob/master/CHANGELOG.md` (1.3.x, and as fallback). Keep *CHANGELOG.md* in the repository root. Links of 2.3.0 into the site: `/`, `/donate`, `/privacy`, `/use/start`, `/use/troubleshooting#could-not-read-account-configuration`, `/use/advanced_topics#which-account-storage-location-should-i-choose` – keep them.
- Text: English, sentence case, no all-caps labels, no "→" appended to links, no decorative numbering (only real sequences use `.steps`). Plain, specific wording; the maintainer writes in first person ("tested by me").

## Design system

- **Colors** from the logo: blue `#3E9EF8`, orange `#FB8C00`. Tokens in *_sass/theme.scss* (`:root`, plus two dark blocks – `[data-theme="dark"]` and `prefers-color-scheme` – keep both in sync). Primary `#1a73cc` (light) / `#3e9ef8` (dark). Orange only as an accent (recommended badge on tabs, left border of "New in").
- **Font**: Atkinson Hyperlegible (OFL, *assets/fonts*), 400/700 + italics. One family for everything.
- **Shapes**: round logo → pill buttons, pill tabs, pill provider chips, round photo with a ring in logo blue.
- **Header**: logo 40px + name (1.3rem), menu Docs / Contribute / Donate, GitHub icon (new tab), theme toggle (small icon, not prominent), **Install is the most prominent element**. Fixed height 3.75rem, `scrollbar-gutter: stable` and reserved space for the toggle so nothing shifts between pages (Firefox too). No shrink-on-scroll (decided against).
- **Hero** (home only): title, URL field with an example database URL that cycles through providers (the one automatic motion; respects reduced motion), tagline, buttons "Install vX" (from `site.github.latest_release`) and "Getting started →" (icon, not text arrow), note "Free and open source, for Windows and Linux.", teaser screenshot with glow.
- **Home**: lead → "New in x.y.z" (generated include) → "What it does" (feature list with icons) → "Supported cloud storage" (pills with URL scheme; maintained = filled, community = dashed) → "About" (photo, link to daniel-boelts.de). No closing call to action (Install is always in the header). License note only in the footer.
- **Other pages**: page banner with title and `description` from front matter. Docs max width 44rem, TOC (`{:toc}`, levels 2..3) on long pages, chapter markers as pills.
- **Install page**: hints for features of a version that isn't released yet are shown only until its release (`before_240` from `site.github.latest_release`, so they disappear by themselves; *website-after-release.yml* rebuilds the site when a release is published). Two levels – platform (Windows/Linux, preselected by user agent), then channel. Windows: Chocolatey (recommended, maintained by me), ZIP, Scoop, PLGX. Linux: portable KeePass + Mono (recommended), distribution package (PLGX). Headings have explicit IDs; anchors `#windows`, `#linux`, `#check`, `#updating`, `#verify` are linked from elsewhere – keep them.
- **Changelog**: one page per version, "Other versions" dropdown (`<details>`), previous/next, link to GitHub release. Generated by *.github/scripts/changelog-for-website.py*; the "New in" on the home page shows the newest introduction that starts with a `### ` heading and stays until a later release brings its own. An unreleased version is announced ("Coming in x.y.z", page "Not released yet"); `/changelog/` redirects to the newest released version.
- **Footer**: columns Product / Project / Legal (imprint on daniel-boelts.de), "Made by Daniel Bölts (Kyrodan)", license line (code MIT, logo CC BY 4.0), trademarks.
- Icons: inline SVGs in *_includes/icon.html* (`{% include icon.html name="..." %}`).

## Pitfalls

- The layout marks external links by replacing `<a href="http` – in raw HTML write `class`/`rel` **before** `href`, otherwise attributes are duplicated.
- kramdown doesn't treat `<details>` as a block element: wrap it in `<div markdown="0">`.
- kramdown doesn't support a backslash line break (GitHub does): the changelog script converts it to two trailing spaces.
- Duplicate IDs: headings inside tab panels need explicit `{#id}`.
- Images inside a flex row (About): the first child needs `flex: none`.
- `[id] { scroll-margin-top }` keeps anchors below the sticky header.

## Preview without staging

Local Jekyll doesn't build on this machine (native gems need a C compiler). Fallback: render the Markdown with the kramdown gem only and take screenshots with headless Edge. Headless Edge has a minimum window width – for mobile, put the page into a 390px wide `<iframe>` in a local HTML file and screenshot that.
