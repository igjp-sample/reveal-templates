# Reveal BI Application Templates

This repository contains templates for creating Reveal BI application projects using different project styles. You can use these templates to quickly set up a new Reveal BI application with your preferred technology stack.

## Create a new Reveal BI application project

| Project Style                           | Command                                                     |
| --------------------------------------- | ----------------------------------------------------------- |
| Node.js Server + Vanilla JS Client      | `npx degit igjp-sample/reveal-templates/nodejs/vanilla`     |
| ASP.NET Core Server + Vanilla JS Client | `npx degit igjp-sample/reveal-templates/aspnetcore/vanilla` |

Once you have completed the previous steps, you can restore packages and run the project by executing the following commands.

### Node.js

```bash
npm ci
npm run dev
```

### ASP.NET Core

You need the .NET 11 SDK, and Node.js 22.13 or later to build the client.

```bash
cd server
dotnet watch
```

This installs the npm packages of the client, starts the server, and opens the browser. When you change the client or the server, the browser reloads by itself. You can also use `dotnet run`. In that case, changes in the server need a restart.

## Build and deploy

### Node.js

Running the following command generates the contents for deployment in the `./dist` folder.

```bash
npm run build
```

You can run the application from the generated `./dist` folder by executing `npm start` in it. A `web.config` file is also placed in the `./dist` folder so that the application can be deployed to Azure Web Apps.

### ASP.NET Core

Running the following command in the `server` folder generates the contents for deployment in the `./bin/Release/net11.0/publish` folder. The client is bundled into the `wwwroot` folder in it.

```bash
dotnet publish
```

You can run the application by executing `dotnet RevealServer.dll` in the generated folder.

> [!NOTE]
> To deploy to a different OS from the one you build on, specify the target, for example `dotnet publish -r linux-x64`. The generated folder is then `./bin/Release/net11.0/linux-x64/publish`. Without it, exporting a dashboard as an image or a PDF does not work on the server, because the export uses a program made for each OS.

## Troubleshooting

### `RevealEnginePrg.exe ENOENT` error when running the app (Node.js)

If you see an error like the following when starting the application:

```
Error: spawn ...\node_modules\reveal-sdk-node\lib\..\native\win-x64\RevealEnginePrg.exe ENOENT
```

it means the native engine binary required by `reveal-sdk-node` has not been downloaded.

This typically happens when npm install scripts are disabled in your environment
(for example, when `ignore-scripts=true` is set in your `.npmrc`). Because the
install script is skipped, the `reveal-sdk-node` package cannot download its
native binary, and the application fails to start.

To fix this, run the following command, which downloads the native binary by
running the package's install script for that single package only:

```bash
npm run rebuild:native
```

After it completes, start the app again with `npm run dev`.

## Deploy to Azure App Service

### Configurations

Set your Reveal license key in the `REVEAL_LICENSE_KEY` environment variable.

> [!NOTE]
> The Node.js version requires a 64-bit environment, so the Free (F1) and Shared (D1) tiers of Azure App Service Plans cannot be used. You need the Basic (B1) tier or higher.

### Node.js + Vanilla

1. Run `npm run build` to generate the deployment contents in the `./dist` folder.
2. Compress the files inside `./dist` into a `.zip` file. Make sure `server.js` and the other files and folders sit at the root of the `.zip` (no extra subfolder).
3. In the Azure App Service portal, open "Deployment Center", choose "Publish files" from "Source", select the `.zip` in the file input that appears, and click "Save". The `.zip` is uploaded, extracted, and the app starts running.

### ASP.NET Core + Vanilla

1. Run `dotnet publish` in the `server` folder.
2. Compress the files inside the `publish` folder into a `.zip` file. Make sure `RevealServer.dll` and the other files and folders sit at the root of the `.zip` (no extra subfolder).
3. Upload the `.zip` in the same way as step 3 of "Node.js + Vanilla". The App Service must use the .NET 11 runtime.

## Licensing

This repository is licensed under the [Unlicense](LICENSE).