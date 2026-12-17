# uSync.Complete demo with Umbraco and Aspire

Three Umbraco sites that stand in for DEV, UAT and PROD, all running on your machine. Use them to try pushing and pulling content and media between environments with [uSync.Complete](https://jumoo.co.uk/usync/).

Built with Umbraco 17.9, uSync 17.6, uSync.Complete 17.8, the [Clean](https://www.nuget.org/packages/Clean) starter kit and Aspire 17.

| Environment | Project | Site | Backoffice |
|---|---|---|---|
| DEV | `uscTest` | https://localhost:44342 | https://localhost:44342/umbraco |
| UAT | `uscTest2` | https://localhost:44343 | https://localhost:44343/umbraco |
| PROD | `uscTest3` | https://localhost:44344 | https://localhost:44344/umbraco |

A badge in each site's header shows which environment you're looking at.

## Run it

You need:

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [Aspire CLI](https://aspire.dev): `dotnet tool install --global Aspire.Cli`

Docker isn't needed. Each site has its own SQLite database.

Trust the local HTTPS certificate (once per machine). The sites call each other over HTTPS, so syncing needs this:

```
dotnet dev-certs https --trust
```

Then, from the root of the repo:

```
aspire run
```

The terminal shows a link to the Aspire dashboard, which lists all three sites with their logs. The first run takes longer, because each site creates its database and installs the starter content.

Log in to any of the backoffices with:

- Email: `admin@example.com`
- Password: `1234567890`

These credentials are public, so only use them locally. Change the password before making a site reachable from the internet.

## Which way content can move

| When you're on | You can push to | You can pull from |
|---|---|---|
| DEV | UAT | UAT, PROD |
| UAT | DEV, PROD | DEV, PROD |
| PROD | DEV, UAT | DEV, UAT |

DEV can't push straight to PROD. Changes made on DEV go to UAT first, and then from UAT to PROD.

This guides people using the backoffice, but it isn't a security boundary: an administrator on DEV can change it.

## Connect the sites (first run only)

uSync.Complete stores its server list in each site's database. The databases aren't in git, so a fresh clone starts with no connections. Keep all three sites running while you set them up.

On **each** site, go to **Settings > uSync Publisher** in the backoffice and use **Add server** to add the other two:

| Name | URL |
|---|---|
| DEV | `https://localhost:44342/umbraco` |
| UAT | `https://localhost:44343/umbraco` |
| PROD | `https://localhost:44344/umbraco` |


Every site can now push to and pull from the others. To stop DEV pushing to PROD, do this **on the DEV site**:

1. Add DEV to its own server list, using the DEV URL above. uSync reads a site's rules from its own entry.
2. Open the DEV entry and find **Connected servers**.
3. Allow push and pull for UAT, but only pull for PROD.

PROD should no longer be offered when you push from DEV.

You don't need to create any keys. The sites sign their requests to each other with a shared key, which Aspire generates on the first run and keeps in your .NET user secrets. Always start the sites with Aspire, because syncing won't work without that key.

## Try it

1. On DEV, edit a page and choose **Save and publish**.
2. Choose **Push to server** and pick UAT.
3. Check the changes in the report, then finish the push.
4. Open the page on UAT to see the change.
5. From the UAT backoffice, push the same page to PROD.

Media works the same way from the Media section. To bring changes back, use **Pull from server**.

Check the **delete missing items** option before you push. When it's on, items that don't exist on the sending site can be deleted from the receiving one.

## How it's set up

- **uSync** saves schema only, such as document types, data types and templates, to each project's `uSync/v17` folder. Content and media are left out (`uSync:Settings` in `appsettings.json`).
- **uSync.Complete** moves content and media directly between the sites. It runs as a trial until you add a licence.
- **Environment badge** text comes from `EnvironmentLabel` in each project's `appsettings.json`.
- **Aspire** starts everything from `apphost.cs`.

## Start again

To reset a site, stop Aspire and delete that project's `umbraco/Data` folder. The next run creates a new database with the starter content, and you'll need to connect that site again.

## How the project was created

```
# Install the matching Umbraco templates
dotnet new install Umbraco.Templates@17.9.0 --force

# Create the solution and project
dotnet new sln --name "uscTest"
dotnet new umbraco --force -n "uscTest" --friendly-name "Administrator" --email "admin@example.com" --password "1234567890" --development-database-type SQLite
dotnet sln add "uscTest"

# Add the starter kit
dotnet add "uscTest" package clean --version 7.0.8
```

The project was then copied to make `uscTest2` and `uscTest3`, and uSync, uSync.Complete and Aspire were added.
