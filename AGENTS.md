# AGENTS.md

This file provides guidance to AI coding agents when working with code in this repository.

## What this repository is

This repository holds starter templates for Reveal BI applications. Users copy one template folder with `npx degit igjp-sample/reveal-templates/<path>`. They get only that folder, not the repository root.

- Each template must be self-contained. It cannot depend on files outside its own folder.
- Everything inside a template folder ends up in the user's project. Keep files for maintainers (such as this one) at the repository root.
- When you add a template, add its `degit` command to the table in `README.md`.

`nodejs/vanilla` (Node.js server and vanilla TypeScript client) is the only template now. The rest of this file is about it.

## Commands

There is no `package.json` at the repository root. Run these in `nodejs/vanilla`.

```bash
npm ci
npm run dev             # Vite client and Express server (port 3000) together
npm run dev:client      # client only
npm run dev:server      # server only (tsx watch)
npm run build           # type check, build, and install production packages into ./dist
npm start               # run the built app from ./dist
npm run rebuild:native  # download the native engine again
```

There are no tests and no linter. `npm run build` runs `tsc` for both workspaces, so it is the way to check types. `npm run dev` does not check types.

If the server fails with `RevealEnginePrg.exe ENOENT`, npm install scripts were disabled and the native engine of `reveal-sdk-node` was not downloaded. Run `npm run rebuild:native`.

## Architecture

`client` and `server` are npm workspaces that share one `package-lock.json`.

- **Client** (`client/src/client.ts`) uses `reveal-sdk` to load a dashboard by name and show it in a `RevealView`.
- **Server** (`server/src/server.ts`) mounts the `reveal-sdk-node` middleware at `/`. The dashboard name matches a file in `server/dashboards` (`Manufacturing` is `Manufacturing.rdash`). A `local:/Samples.xlsx` URI in the client points to a file in `server/data`.

In development, the browser talks to the Vite server, and Vite sends Reveal requests to port 3000. The proxy pattern in `client/vite.config.ts` must match every Reveal endpoint, and it is case-sensitive. Exporting was once broken because `/Dashboard...` was not matched, and exporting as an image or a PDF because `/tools/...` was not matched. If a Reveal feature works in the built app but not in `npm run dev`, check this pattern first.

In production, there is no Vite. Express serves the built client from `public` and handles the Reveal requests on the same port.

The server uses paths relative to the current directory (`public`, `data`, `dashboards`). It must start from `server/` in development and from `dist/` in production. The npm scripts already do this.

### Build output

`npm run build` puts these parts together in `nodejs/vanilla/dist`.

1. Vite writes the client to `dist/public`.
2. `tsc` writes `server.js` to `dist`, and `copyfiles` copies `dashboards`, `data`, `public`, and `web.config`. A new folder that the server reads at run time must be added to the `copy` script in `server/package.json`.
3. `server/package.deploy.json` is copied to `dist/package.json`, and production packages are installed there without a lock file.

### Dependency versions

To update the Reveal SDK or any other package, follow the steps in `.claude/skills/update-dependencies/SKILL.md`. They also cover how to verify the result.

The Reveal SDK version is written in three files. Update them together, and then update `package-lock.json`.

- `client/package.json` (`reveal-sdk`)
- `server/package.json` (`reveal-sdk-node`)
- `server/package.deploy.json` (`reveal-sdk-node`, the version that the deployed app uses)

Any other runtime package of the server must also be in both `server/package.json` and `server/package.deploy.json`. If it is missing from the second one, it works in development but not in `dist`.

## Deployment

The target is Azure App Service with iisnode. `web.config` sends all requests to `server.js`. The steps are in `README.md`.

- The server reads `REVEAL_LICENSE_KEY` (the Reveal license) and `PORT` (default 3000) from environment variables.
- Azure App Service needs the Basic (B1) tier or higher, because the Reveal engine needs a 64-bit environment.
