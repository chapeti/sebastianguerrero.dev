# AGENTS.md

Guidance for AI coding agents working in this repository (`chapeti/sebastianguerrero.dev.new`), the source of https://sebastianguerrero.dev: a personal résumé site built with ASP.NET Core MVC.

## Project overview

- **Type**: single ASP.NET Core MVC web app. No database, no authentication, no API endpoints, no third-party NuGet packages, no tests.
- **Target framework**: `net10.0` (LTS). The project references only the framework, so it builds with any installed .NET SDK 10 or newer.
- **Layout**: one project (`SebastianGuerrero.csproj`, root namespace `SebastianGuerrero`) with a single controller and three actions.
- **Content**: a one-page scrolling site. Almost everything visible lives in one view, `Views/Home/Index.cshtml`.

## Commands

Run from the repository root.

| Task | Command |
| --- | --- |
| Restore (first time, or after editing the `.csproj`) | `dotnet restore` |
| Build | `dotnet build` |
| Run locally | `dotnet run` |
| Production build | `dotnet build -c Release` |
| Publish output folder | `dotnet publish -c Release` |

`dotnet run` serves the app at `https://localhost:7209` and `http://localhost:5209` (`Properties/launchSettings.json`).

There is no test project, linter, or formatter, so `dotnet build` is the only automated check. It compiles C# only; errors in `.cshtml` files appear when a page is requested. After editing a view, run the app and open the page in a browser.

## Deployment

- **Target**: Azure App Service `sebastianguerrerodev` (resource group `web-apps-rg`, subscription `d013e947-4c84-40d8-afe8-c676f1888f7a`). The site is also reachable at `https://sebastianguerrerodev.azurewebsites.net`.
- **Mechanism**: Web Deploy (MSDeploy, `WMSVC`) through a publish profile kept in the git-ignored `Properties/PublishProfiles/` folder, normally from Visual Studio. `dotnet publish` only writes a local folder and does not deploy. The profile exists only on the machine that publishes.
- **Credentials**: the publish profile stores the deployment username and, in its `.pubxml.user` companion file, the encrypted deployment password. Both live in the ignored `Properties/` folder. Never copy them into a tracked file.
- **CI/CD**: none. `.github/workflows` exists but is empty. Publishing happens from a developer machine that holds the publish profile.
- **Stale files**: the profile sets `SkipExtraFilesOnServer` to `true`, so a file deleted from the repository stays on the server until it is removed there manually.
- **Environments**: `appsettings.json` sets `AllowedHosts` to `*`. `appsettings.Development.json` only contains logging settings and does not change behavior. Outside Development, `Program.cs` turns on the exception handler, HSTS and HTTPS redirection.

## Where things are

| Path | Purpose |
| --- | --- |
| `SecurityHeaders.cs` | Security headers and the Content Security Policy. Applies to every response. |
| `Program.cs` | All application setup: MVC services, exception handler, HTTPS redirection, security headers, static files, authorization middleware, default route `{controller=Home}/{action=Index}/{id?}`. |
| `Controllers/HomeController.cs` | `Index` (the site), `Privacy`, `Error` (non-development exception handler target). |
| `Models/ErrorViewModel.cs` | The only model. Used by the error page. |
| `Views/Shared/_Layout.cshtml` | Page shell. Loads every CSS and JS file through `<environment>` tags; the Development block and the Staging/Production block list the same files. Also embeds Google Analytics and the Calendly badge widget. |
| `Views/Home/Index.cshtml` | The whole page: an inline `<style>` block (lines 1-203), GitHub corner, hero with background video, navbar, then one `<section id="...">` per block. About 2100 lines. |
| `Views/Shared/Error.cshtml`, `Views/Home/Privacy.cshtml` | Default error and privacy views. `Privacy` still shows the template placeholder text. |
| `Views/_ViewStart.cshtml`, `Views/_ViewImports.cshtml` | `_ViewStart` sets `_Layout` for every view; `_ViewImports` adds the MVC tag helpers. |
| `Views/Shared/_ValidationScriptsPartial.cshtml`, `Views/Shared/_Layout.cshtml.css` | Unused template files from the default MVC project template. |
| `wwwroot/css/berg.css` | Main stylesheet: a customized copy of the BERG résumé template v2.0 (3050 lines, numbered sections listed in the header comment). |
| `wwwroot/css/fonts.css`, `wwwroot/fonts/` | Self-hosted Lato and Raleway (WOFF2). The page no longer loads Google Fonts. |
| `wwwroot/css/colors/*.css` | Color variants. `_Layout.cshtml` loads `colors/blue.css`. |
| `wwwroot/js/` | Site scripts, all jQuery based. See "Front-end". |
| `wwwroot/lib/` | Vendored front-end libraries (about 30 MB): Bootstrap 3.3.6, jQuery 2.2.4, Isotope, FlexSlider, Magnific Popup, Font Awesome 4, and more. |
| `wwwroot/images/` | Images, including `portfolio/` with `project-image-*.webp`. |
| `wwwroot/videos/` | Hero background videos (about 37 MB). |
| `wwwroot/other/` | Résumé PDF: `000-RESUME-Sebastian Guerrero-en.pdf`. |
| `wwwroot/_references.js` | Visual Studio JS IntelliSense reference list. Not loaded by the site. |
| `Properties/` (git-ignored, local only) | `launchSettings.json` (local run profiles and ports) and `PublishProfiles/` (Web Deploy profiles for the Azure App Service). Not in the repository. |
| `SebastianGuerrero.sln` | Visual Studio solution. |
| `SebastianGuerrero.csproj.user` | Visual Studio per-user settings. Tracked in git although it is user specific. |
| `README.md` | Public description of the repository. |

## Front-end

- **Legacy stack**: Bootstrap 3 and jQuery 2 with jQuery plugins. Do not introduce npm, a bundler, TypeScript, or a new UI framework unless explicitly asked.
- **No build pipeline**: files in `wwwroot` are served as is by static file middleware. There is no bundling or minification step.
- **Layout duplicates per environment**: any change to a `<link>` or `<script>` in `_Layout.cshtml` must be made in both the Development and the Staging/Production blocks.
- **Theme color**: to change the accent color, change the `css/colors/*.css` link in both blocks of `_Layout.cshtml`.
- **Page-level styles**: `Index.cshtml` starts with about 200 lines of inline CSS. Add styles for the page there, or in `berg.css` when they belong to the theme.
- **Scripts loaded by the layout** (in order): jQuery, Bootstrap JS, jpreloader, detectmobilebrowser, debouncer, jquery.easing, jquery.sticky, jquery.inview, jquery.matchheights, Magnific Popup, FlexSlider, countTo, Isotope, then `js/personal.js`, `js/filterable-portfolio.js`, `js/animation.js`, `js/site.js`.
- **Script files not loaded anywhere**: `bg-carousel.js`, `contact.js`, `map.js`, `parallax.js`, `project-slider.js`, `slideshow.js`, `text-rotator.js`, `text-slider.js`. They are leftovers from the template and are not referenced by the layout or by `Index.cshtml`. `site.min.js` is an empty file. `site.js` holds only a comment.
- **Script load order matters**: most scripts load with `async`, so init code is guarded by plugin checks (for example `if ($.fn.jpreLoader)` in `personal.js`) and `$(window).smartload(...)` from `debouncer.js`. Keep that pattern when adding scripts.
- **Asset URLs in the view**: `Index.cshtml` refers to assets with relative URLs (`images/...`, `videos/...`, `other/...`). Keep that form when adding references there.
- **`img-lazy-load` class**: images in the view carry this class. Keep it on images you edit.
- **Hero video**: `<video id="bgvid">` in `Index.cshtml` plays `videos/code_whiteblack_07.mp4`. Only one of the three videos in `wwwroot/videos` is used by the page.
- **Third-party embeds**: Google Analytics (property `UA-66913565-1`) and the Calendly badge widget are hardcoded in `_Layout.cshtml`.
- **Content Security Policy**: defined in `SecurityHeaders.cs` and sent with every response. When you add a script, stylesheet, font, or other resource from a new host, allow that host in the matching directive or the browser silently blocks it. `script-src` carries `'unsafe-inline'` because Google Analytics injects inline code at runtime. Scripts and styles load with `async`, so test changes in the browser console, where CSP violations are reported.
- **CSP origins that are easy to miss**: Calendly loads its files from `assets.calendly.com` but embeds the scheduling page from `https://calendly.com`, so `frame-src` needs both. Portfolio videos open in a Magnific Popup iframe served from `https://www.youtube.com` (see `personal.js`), which also belongs in `frame-src`. Cloudflare injects its traffic beacon from `https://static.cloudflareinsights.com` when the site is served through Cloudflare, so it belongs in `script-src`. A CSP problem inside a popup only shows when the popup is opened, so open each popup after changing the policy.

## Editing content

The site has no CMS and no data model: content is edited directly in the markup.

- **Sections**: the page is a sequence of `<section id="...">` elements in `Index.cshtml`, in this order: `profile`, `portfolio`, `services`, `strengths`, `resume`, `skills`, `knowledge`, `accolades` (hidden), `milestones`, `work-process` (hidden), `contact`. The hero is `<header id="home">` and the footer follows `contact`.
- **Section ids are contracts**: the navbar links, hero button, anchor scrolling in `personal.js`, and CSS rules in `berg.css` depend on them. Do not rename a section id without updating the navbar and `berg.css`.
- **Portfolio**: inside `#portfolio`, each project is a hand-written block with an image from `wwwroot/images/portfolio/`, a Magnific Popup modal (`<a class="popup-modal" href="#...-modal-info">`), and a filter class (`skeddoc`, `lawpanel`). The filter buttons above use `data-filter` with those class names. A new project needs the image, the block, the modal, and, if it belongs to a new category, a filter button plus the Isotope class.
- **Résumé PDF**: replace `wwwroot/other/000-RESUME-Sebastian Guerrero-en.pdf`, keeping the filename, because `Index.cshtml` links to it with an absolute path (`/other/...`). Update the link if the filename changes.
- **Résumé timeline**: the `resume` section is the largest block (lines 845-1536) and holds the work history as collapsible Bootstrap 3 panels. Each entry uses `panel-group`, `panel`, `panel-heading`, and `panel-body` classes; keep that structure.
- **Hidden sections**: `accolades` and `work-process` are kept in markup but hidden with `style="display: none"`. The navbar's References link is hidden the same way and points to `#references`, a section that does not exist in the page.
- **Contact**: the `contact` section shows an email link only; there is no contact form and no backend handler. `contact.js` handles a `#contact-form` that does not exist in the page.
- **Template leftovers**: the hidden `work-process` section still contains the template's placeholder text ("Lorem ipsum..."). Replace such text with real content rather than restyling it.
- **Fonts and icons**: Lato and Raleway are served from `wwwroot/fonts` through `wwwroot/css/fonts.css`. Font Awesome 4 and the Icons-Mind icon font come from `wwwroot/lib`. Icon classes (`fa fa-*`, `icon-*`) come from those sets.

## Working conventions

- **Do not edit vendored code** under `wwwroot/lib`. Do not upgrade those libraries ad hoc; ask first, because the site depends on Bootstrap 3 markup and jQuery 2 APIs.
- **Line endings are mixed per file**: Razor views, C#, JSON and `wwwroot/js` use CRLF, while `berg.css` and `wwwroot/css/colors/*.css` use LF. `core.autocrlf` is `true`. Match the line endings of the file you edit; do not convert whole files.
- **Ignored folders**: `.vs/`, `bin/`, `obj/` and `Properties/` are listed in `.gitignore`, and nothing inside them is tracked. `bin/` and `obj/` are build output; never edit them by hand. `Properties/launchSettings.json` is required by `dotnet run` and by Visual Studio, so a fresh clone cannot run the app until that file is recreated; `Properties/PublishProfiles/` is needed only for publishing.
- **Tracked user settings**: `SebastianGuerrero.csproj.user` is tracked, so Visual Studio rewrites it (last used profile, active debug profile) and it shows up as modified. Do not include it in a commit unless the change is intended.
- **Résumé PDF and media** are tracked binary files; `git diff` shows them only as size changes. Avoid unnecessary re-encoding of images and videos.
- **Commit messages** in this repository are short, sentence-case lines (for example "Updating Resume and intro."). Follow that style.
- **Do not commit secrets**: publish credentials, connection strings, API keys.

## Repository state notes

These are observations, not tasks. Do not fix them unless asked.

- The front-end libraries still in use are old: Bootstrap 3.3.6 and jQuery 2.2.4 have published XSS advisories, and Magnific Popup, FlexSlider, and Isotope date from 2015-2016. The page has no user input, so they are hard to exploit here, but scanners flag them.
- The whole page lives in one 2100-line view with an inline style block. Splitting content into partials would help, but it is a structural change.
- Eight template scripts in `wwwroot/js` are not loaded anywhere, and `site.min.js` and `site.js` are effectively empty.
- The navbar has a hidden link to `#references`, which does not exist.
- The "Fork me on GitHub" corner links to `https://github.com/chapeti/sebastianguerrero.dev`, a different repository from this one (`sebastianguerrero.dev.new`).
- The README invites forking, but the repository has no `LICENSE` file.
- The hero paragraph and other personal facts are hardcoded in the view; keep them in sync with the résumé PDF.
- The hidden `work-process` section still contains placeholder ("Lorem ipsum") text.
- The résumé PDF link in `Index.cshtml` uses an absolute path (`/other/...`) while every other asset reference in the view is relative.
