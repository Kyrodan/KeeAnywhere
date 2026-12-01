# Creates one website page per version from CHANGELOG.md: docs/changelog/<version>.md -> /changelog/<version>/
# - "Other versions" (a <details> list, works without JavaScript) and links to the previous and next version
# - /changelog/ redirects to the newest version (jekyll-redirect-from); the KeeAnywhere plugin opens the page
#   of the installed version
# - sections "## x.y.z (unreleased)" only with --include-unreleased (staging)
# - links issue numbers (\#123) and GitHub user names (@name)
# - docs/_includes/latest-release.md: "New in x.y.z" for the home page
# Usage: python3 changelog-for-website.py CHANGELOG.md docs/changelog [--include-unreleased]
import html
import os
import re
import sys

source, pages = sys.argv[1], sys.argv[2]
# the home page includes the news of the newest version from docs/_includes
news_include = os.path.join(os.path.dirname(os.path.normpath(pages)), '_includes', 'latest-release.md')
include_unreleased = '--include-unreleased' in sys.argv[3:]
repository = 'https://github.com/Kyrodan/KeeAnywhere'


def links(text):
    # links to this website are internal: relative, same tab, and on staging they stay on staging
    text = text.replace('](https://keeanywhere.de/', '](/')
    # line break with a backslash at the end of a line (GitHub) is two spaces in kramdown
    text = re.sub(r'\\\n', '  \n', text)
    text = re.sub(r'\\#(\d+)', r'[#\1](' + repository + r'/issues/\1)', text)
    return re.sub(r'(?<![\w/`.@-])@([A-Za-z0-9](?:[A-Za-z0-9-]*[A-Za-z0-9])?)\b', r'[@\1](https://github.com/\1)', text)


def raw(text):
    # the changelog is processed by Liquid: '{{' or '{%' in it must not be interpreted
    return '{% raw %}\n' + text.strip() + '\n{% endraw %}\n'


text = open(source, encoding='utf-8').read().replace('\r\n', '\n')
versions = []
for section in re.split(r'(?m)^(?=## )', text):
    m = re.match(r'## (\S+) \(([^)]*)\)\n', section)
    if not m:
        continue
    if m.group(2) == 'unreleased' and not include_unreleased:
        continue
    versions.append({'version': m.group(1), 'date': m.group(2), 'body': links(section[m.end():])})


def released(v):
    return v['date'] != 'unreleased'


def picker(current):
    items = ''
    for v in versions:
        label = 'released ' + v['date'] if released(v) else 'not released yet'
        attr = ' aria-current="page"' if v is current else ''
        items += '<li><a href="/changelog/%s/"%s><span>%s</span><span class="version-picker-date">%s</span></a></li>' % (
            v['version'], attr, html.escape(v['version']), html.escape(label))
    # div with markdown="0": kramdown doesn't know <details> as a block element and would wrap it in <p>
    return ('<div markdown="0"><details class="version-picker">'
            '<summary>Other versions</summary>'
            '<ul>' + items + '</ul></details></div>\n\n')


os.makedirs(pages, exist_ok=True)
newest = versions[0] if versions else None
for i, v in enumerate(versions):
    newer = versions[i - 1]['version'] if i > 0 else None
    older = versions[i + 1]['version'] if i + 1 < len(versions) else None
    nav = '<nav class="version-nav" aria-label="Versions">'
    nav += '<a href="/changelog/%s/">&larr; %s</a>' % (older, older) if older else '<span></span>'
    nav += '<a href="/changelog/%s/">%s &rarr;</a>' % (newer, newer) if newer else '<span></span>'
    nav += '</nav>'
    page = '---\n'
    page += 'title: KeeAnywhere %s\n' % v['version']
    page += 'description: %s\n' % ('Released on ' + v['date'] if released(v) else 'Not released yet')
    page += 'permalink: /changelog/%s/\n' % v['version']
    if v is newest:
        page += 'redirect_from: /changelog/\n'
    page += '---\n'
    page += picker(v)
    page += '<div class="changelog" markdown="1">\n' + raw(v['body']) + '</div>\n\n' + nav + '\n'
    if released(v):
        page += ('\n<p class="page-meta">This version on <a class="external" target="_blank" rel="noopener noreferrer" '
                 'href="%s/releases/tag/v%s">GitHub Releases</a>, with its files. The whole changelog is also in the '
                 '<a class="external" target="_blank" rel="noopener noreferrer" href="%s/blob/master/CHANGELOG.md">repository</a>.</p>\n'
                 % (repository, v['version'], repository))
    with open(os.path.join(pages, v['version'] + '.md'), 'w', encoding='utf-8') as f:
        f.write(page)

# Home page "New in x.y.z": the introduction (the text before "### New/Fixed/Improved") of the newest version
# that has one - it stays until a later release brings its own introduction. A newer release without an
# introduction (e.g. a bugfix release) gets one line above it.
def intro_of(v):
    return re.split(r'(?m)^### (?:New|Fixed|Improved)\s*$', v['body'])[0].strip()


def when(v):
    return 'released on ' + v['date'] if released(v) else 'not released yet'


if newest:
    # only introductions with their own heading (like 2.4.0) - older versions have plain notes there
    featured = next((v for v in versions if intro_of(v).startswith('### ')), newest)
    news = '<section class="release-news" markdown="1">\n\n'
    if featured is not newest:
        news += '<p class="release-latest">Latest version: <a href="/changelog/%s/">%s</a>, %s.</p>\n\n' % (
            newest['version'], newest['version'], when(newest))
    news += '## New in %s {#new}\n\n' % featured['version']
    if intro_of(featured):
        news += raw(intro_of(featured)) + '\n'
    news += '<p class="release-meta">%s. <a href="/changelog/%s/">All changes in %s</a></p>\n\n</section>\n' % (
        when(featured).capitalize(), featured['version'], featured['version'])
    os.makedirs(os.path.dirname(news_include), exist_ok=True)
    with open(news_include, 'w', encoding='utf-8') as f:
        f.write(news)

print('%d versions' % len(versions))
