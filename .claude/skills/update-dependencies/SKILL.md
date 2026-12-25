---
name: update-dependencies
description: Update the versions used by a Reveal template in this repository, both the Reveal SDK and everything else (TypeScript, Vite, Express, tsx, type packages, NuGet packages, and so on), then verify the template and commit. Use when the user asks to upgrade Reveal to a new version, to update all packages, or to refresh dependencies. Triggers on prompts like "Reveal を 2.x に上げて", "パッケージを最新にして", "バージョンを全部更新して", "update the dependencies".
---

# Update the dependencies of a template

Do the work in two stages, and make one commit for each stage. If something breaks, this shows which stage caused it.

1. The Reveal SDK
2. All other packages

If the user asks for only one of them, do only that stage.

If the user does not name a template, update all of them. Work on one template at a time, and make separate commits for each. All templates should end up with the same Reveal version.

Read `AGENTS.md` first. It explains the build output and lists the files that hold the same version.

The steps below are for `nodejs/vanilla`. Run them in that folder, not at the repository root. For `aspnetcore/vanilla`, replace "Before you start", the two stages, and "Verify" with the steps in "The ASP.NET Core template". "Tag" and "Report" are the same.

## Before you start

- Check that `git status` is clean, and that ports 3000, 3100, and 5173 are free.
- Run `npm ci`. `npm outdated` needs the installed packages to show the current versions.

## Stage 1. Reveal SDK

1. Find the latest stable version. Do not use a preview, rc, or alpha version unless the user asks for it. `reveal-sdk` and `reveal-sdk-node` must have the same version.

   ```bash
   npm view reveal-sdk version
   npm view reveal-sdk-node version
   ```

2. Write the exact version (no `~` or `^`) in all three files.
   - `client/package.json` (`reveal-sdk`)
   - `server/package.json` (`reveal-sdk-node`)
   - `server/package.deploy.json` (`reveal-sdk-node`)
3. Run `npm install` to update `package-lock.json`.
4. Add an entry with today's date at the top of `RELEASE-NOTES.txt` at the repository root. Follow the form of the newest entry, and keep the CRLF line endings.
5. Do everything in "Verify", except the hot reload check.
6. Commit, for example `Upgrade the Reveal version to 2.3.2 (Node.js/Vanilla)`.

## Stage 2. All other packages

1. Run `npm outdated`. The `Latest` column is the target, and major versions are included. The user may have set `min-release-age` in npm to avoid versions that were published only a few days ago. `npm outdated` follows this setting, but `npm view` does not. Do not work around it.
2. Update the versions in `package.json`, `client/package.json`, and `server/package.json`. Keep the prefix (`~` or `^`) that each entry already has.
   - `typescript` is in both `client` and `server`. Keep them the same.
   - Every runtime package of the server (`dependencies`, such as `express`) is also in `server/package.deploy.json`. `npm outdated` does not look at that file, so update it by hand.
3. Run `npm install`, and then `npm update` to refresh the indirect packages in `package-lock.json`. After that, `npm outdated` should print nothing.
4. For each major update, read the release notes for breaking changes. If the build fails, try a small fix in the configuration or the source. If that is not enough, go back to the previous major version of that package and tell the user why.
5. Run `npm audit`. Never run `npm audit fix --force`, because it can downgrade `reveal-sdk-node` to a very old version. Warnings that come only from the packages under `reveal-sdk-node` cannot be fixed here. Report them.
6. Do everything in "Verify".
7. Commit, for example `Update the npm packages, including TypeScript 7 and Express 5.3 (Node.js/Vanilla)`.

## Verify

A successful build is not enough, because `npm run build` does not start the app.

1. **Clean install.** Run `npm ci`. This is what the users of the template run.
2. **Build.** Empty the `dist` folder, and then run `npm run build`. If old files stay there, `npm install` in `dist` can keep old packages. Check that `dist/node_modules` has the new versions of `reveal-sdk-node` and `express`.
3. **Start both apps in the background.** They can run at the same time.

   ```bash
   BROWSER=none npm run dev   # client on 5173, server on 3000
   PORT=3100 npm start        # the built app in ./dist
   ```

   `BROWSER=none` stops Vite from opening a browser window. In PowerShell, set the variables with `$env:BROWSER` and `$env:PORT`.
4. **Dashboard.** Open `http://localhost:5173/` and `http://localhost:3100/` in a real browser (Playwright). On both pages, the Manufacturing dashboard must show its charts, and the console must have no errors. Take a screenshot and look at it.
5. **Export, on port 5173.** Open the "More Options" menu, choose "Export", then "Excel", and then "Export Excel". The file must download. Do the same with "PDF". It uses another endpoint (`/tools`), and its button can take several seconds to appear. This checks that the Vite proxy still covers the Reveal endpoints. If it fails only here and not on port 3100, check the proxy pattern in `client/vite.config.ts`.
6. **Hot reload.** Do this while `npm run dev` is running.
   - Add a temporary line to `client/src/client.ts`, such as `document.title = "check";`. The page must reload by itself and show the change.
   - Add a temporary `console.info` line to `server/src/server.ts`. The server must restart by itself and print the line.
   - Change one file at a time. If the page reloads while the server is restarting, the dashboard request fails with 502. This is not a bug.
   - Remove both lines, and check with `git status` that the two files are unchanged.
7. **Clean up.** Stop the processes that you started, and delete the files that the browser tool left in the repository (such as `.playwright-mcp`).

## The ASP.NET Core template

Run the commands in `aspnetcore/vanilla`.

### Before you start

- Check that `git status` is clean, and that ports 5250, 5251, and 5300 are free.
- Run `npm ci` in `client`.

### Stage 1. Reveal SDK

1. Find the latest stable version. `reveal-sdk` and `Reveal.Sdk.AspNetCore` must have the same version.

   ```bash
   npm view reveal-sdk version
   dotnet package search Reveal.Sdk.AspNetCore --exact-match --source https://api.nuget.org/v3/index.json
   ```

2. Write the exact version in both files.
   - `client/package.json` (`reveal-sdk`)
   - `server/RevealServer.csproj` (`Reveal.Sdk.AspNetCore`)
3. Run `npm install` in `client` to update `package-lock.json`.
4. Add an entry to `RELEASE-NOTES.txt`, in the same way as for `nodejs/vanilla`.
5. Do everything in "Verify" below, except the hot reload check.
6. Commit, for example `Upgrade the Reveal version to 2.3.2 (ASP.NET Core/Vanilla)`.

### Stage 2. All other packages

1. In `client`, update the npm packages in the same way as for `nodejs/vanilla`. Use the same versions of `typescript` and `vite` as `nodejs/vanilla/client`.
2. In `server`, run `dotnet package list --outdated`, and update `RevealServer.csproj` if it lists anything. At the time of writing, the Reveal SDK is the only NuGet package there.
3. Run `npm audit` in `client`, and `dotnet package list --vulnerable --include-transitive` in `server`.
4. Do everything in "Verify" below.
5. Commit, for example `Update the npm packages (ASP.NET Core/Vanilla)`.

Do not change the .NET version (`TargetFramework`) unless the user asks for it. If you change it, also update the .NET version and the `bin/Release/net11.0` paths in `README.md` and `AGENTS.md`.

### Verify

1. **Clean install.** Delete `client/node_modules`, `server/bin`, and `server/obj`. The next step must install the npm packages by itself.
2. **Build.** Run `dotnet publish` in `server`. There must be no warnings from `dotnet`. A Vite message about the chunk size is normal.
3. **Start both apps in the background.** They can run at the same time.

   ```bash
   # In server. Vite on 5251, ASP.NET Core on 5250
   BROWSER=none dotnet watch --non-interactive

   # In server/bin/Release/net11.0/publish. The app must start from this folder
   ASPNETCORE_URLS=http://localhost:5300 dotnet RevealServer.dll
   ```

4. **Dashboard.** Check `http://localhost:5251/` and `http://localhost:5300/` in the same way as for `nodejs/vanilla`.
5. **Export, on port 5251.** Export to Excel and to PDF, in the same way as for `nodejs/vanilla`.
6. **Hot reload.** Do this while `dotnet watch` is running.
   - Add a temporary line to `client/src/client.ts`. The page must reload by itself and show the change.
   - Add a temporary `Console.WriteLine` line before `app.Run();` in `server/Program.cs`. The server must restart by itself and print the line, and the page must show the dashboard again.
   - Remove both lines, and check that the two files are unchanged.
7. **Clean up.** Stop the processes that you started. Ports 5250 and 5251 must be free again. If Vite is still running, check `server/ViteDevServer.cs`. Delete the files that the browser tool left.

## Tag

Create and push a tag only when the user asks for it.

- The name is `<template path>/<Reveal SDK version>`, for example `nodejs/vanilla/2.3.2` or `aspnetcore/vanilla/2.3.2`. There is no `v` prefix. Run `git tag` to see the existing ones.
- Put it on the last commit of the update, after both stages are done and verified.
- If the tag already exists (for example, only the other packages were updated), do not move it. Ask the user what to do.
- Push the branch and the tag together.

  ```bash
  git tag nodejs/vanilla/2.3.2
  git push --atomic origin main refs/tags/nodejs/vanilla/2.3.2
  ```

## Report

Tell the user these things.

- The old and new version of each package, with major updates marked
- What you verified, and anything that you could not verify
- Packages that you did not update, and the reason
- The `npm audit` and NuGet vulnerability warnings that remain

Do not push unless the user asks for it.

If a step here was wrong or missing, fix this file too.
