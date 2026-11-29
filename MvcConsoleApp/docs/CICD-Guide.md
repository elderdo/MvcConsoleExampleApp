# GitHub Actions CI/CD Guide for Beginners

This guide explains how to set up and use **GitHub Actions** (Continuous Integration/Continuous Deployment) for your .NET projects, just like we did for the MVC Console Example App.

## 📚 Table of Contents

1. [What is CI/CD?](#what-is-cicd)
2. [How Our Workflow Works](#how-our-workflow-works)
3. [File Structure](#file-structure)
4. [Understanding the Workflow File](#understanding-the-workflow-file)
5. [How to Set It Up in Your Own Project](#how-to-set-it-up-in-your-own-project)
6. [Viewing Workflow Results](#viewing-workflow-results)
7. [Adding the Build Badge](#adding-the-build-badge)
8. [Common Workflow Customizations](#common-workflow-customizations)
9. [Troubleshooting](#troubleshooting)

---

## What is CI/CD?

**CI/CD** stands for **Continuous Integration** and **Continuous Deployment**:

### Continuous Integration (CI)

Automatically builds and tests your code every time you push changes to GitHub. This catches bugs early.

**Benefits:**

- ✅ Catch breaking changes immediately
- ✅ No need to manually run builds
- ✅ Everyone knows if the code is working
- ✅ Save time and prevent "it works on my machine" problems

### Continuous Deployment (CD)

Automatically deploys your code to production or staging environments (we're not doing this in this example, but it's the next step).

**Without CI/CD:** You push code → hope it builds → hope tests pass → manually check everything  
**With CI/CD:** You push code → GitHub automatically builds, tests, and reports status ✅

---

## How Our Workflow Works

Here's what happens when you push to GitHub:

```text
You push code to GitHub
        ↓
GitHub Actions triggers automatically
        ↓
Create a fresh Ubuntu Linux machine
        ↓
Install .NET 11.0
        ↓
Restore NuGet packages
        ↓
Build the solution (Release mode)
        ↓
Run any tests
        ↓
Report pass/fail status back to GitHub
        ↓
Badge in README turns green ✅ or red ❌
```

---

## File Structure

For CI/CD to work, you need this folder structure in your repository root:

```text
YourRepository/
├── .github/
│   └── workflows/
│       └── build.yml          ← The workflow file (GitHub Actions magic!)
├── YourProject.sln
├── Project1/
│   └── Project1.csproj
├── Project2/
│   └── Project2.csproj
└── README.md
```

**Important:** The `.github` folder must be at the **repository root**, not inside a project folder.

---

## Understanding the Workflow File

Here's the workflow file explained line-by-line:

```yaml
name: Build and Test
```

**What:** The name displayed in GitHub's Actions tab
**Why:** Makes it easy to identify which workflow is running

---

```yaml
on:
  push:
    branches: [main, master, develop]
  pull_request:
    branches: [main, master, develop]
```

**What:** When this workflow runs
**Why:**

- Runs on every `push` to those branches
- Also runs when a PR is opened/updated against those branches
- Skips feature branches to save time and money

**Common variations:**

```yaml
# Run on every push to any branch
on: [push]

# Run only on specific branches
on:
  push:
    branches: [ main, production ]

# Run on schedule (e.g., nightly builds)
on:
  schedule:
    - cron: '0 2 * * *'  # 2 AM UTC daily
```

---

```yaml
jobs:
  build:
    runs-on: ubuntu-latest
```

**What:** Create a job called "build" running on Ubuntu
**Why:**

- Ubuntu is free for open-source repos
- For private repos, the first 2000 minutes/month are free
- Could also use `windows-latest` or `macos-latest`

---

```yaml
steps:
  - name: Checkout code
    uses: actions/checkout@v4
```

**What:** Download your repository code to the runner machine
**Why:** The machine needs your source code to build it
**`uses: actions/checkout@v4`:** This is a pre-built GitHub Action (like a plugin)

---

```yaml
- name: Setup .NET
  uses: actions/setup-dotnet@v4
  with:
    dotnet-version: "11.0.x"
```

**What:** Install .NET 11.0
**Why:** The runner machine doesn't have .NET pre-installed
**`11.0.x`:** Use any patch version of .NET 11.0 (e.g., 11.0.1, 11.0.2, etc.)

**For other versions:**

```yaml
dotnet-version: '8.0.x'   # Latest .NET 8
dotnet-version: '7.0.100' # Specific version
```

---

```yaml
- name: Restore dependencies
  run: dotnet restore
```

**What:** Download NuGet packages
**Why:** Your projects depend on NuGet packages listed in `.csproj` files
**`run`:** Execute a command directly (not a pre-built action)

---

```yaml
- name: Build solution
  run: dotnet build --configuration Release --no-restore
```

**What:** Compile your code
**Why:** Catches syntax errors and compilation problems
**`--configuration Release`:** Build in Release mode (optimized)
**`--no-restore`:** Skip restore since we just did it

---

```yaml
- name: Run tests
  run: dotnet test --configuration Release --no-build --verbosity normal
```

**What:** Execute unit tests
**Why:** Ensures code behaves as expected
**`--no-build`:** Skip rebuild since we just built
**`--verbosity normal`:** Show test results

---

## How to Set It Up in Your Own Project

### Step 1: Create the Workflow Directory

In your repository root, create: `.github/workflows/`

```bash
mkdir -p .github/workflows
```

### Step 2: Create the Workflow File

Create `.github/workflows/build.yml` with this content:

```yaml
name: Build and Test

on:
  push:
    branches: [main, master, develop]
  pull_request:
    branches: [main, master, develop]

jobs:
  build:
    runs-on: ubuntu-latest

    steps:
      - name: Checkout code
        uses: actions/checkout@v4

      - name: Setup .NET
        uses: actions/setup-dotnet@v4
        with:
          dotnet-version: "8.0.x" # Change to your .NET version

      - name: Restore dependencies
        run: dotnet restore

      - name: Build solution
        run: dotnet build --configuration Release --no-restore

      - name: Run tests
        run: dotnet test --configuration Release --no-build --verbosity normal
```

**Important:** YAML is whitespace-sensitive. Use spaces, not tabs!

### Step 3: Adjust for Your Project

Change these to match your setup:

| Setting          | Default                 | Change to                                          |
| ---------------- | ----------------------- | -------------------------------------------------- |
| `dotnet-version` | `'11.0.x'`              | Your target framework (e.g., `'8.0.x'`, `'7.0.x'`) |
| `branches`       | `main, master, develop` | Your actual branch names                           |

### Step 4: Commit and Push

```bash
git add .github/workflows/build.yml
git commit -m "Add GitHub Actions CI/CD workflow"
git push origin main
```

### Step 5: Watch It Run

Go to your GitHub repo → **Actions** tab → You'll see the workflow running!

---

## Viewing Workflow Results

### On GitHub

1. Go to your repository on GitHub
2. Click the **Actions** tab
3. See all past and current workflow runs
4. Click a run to see detailed logs for each step
5. See which step failed (if any)

### In README

The build badge shows at a glance:

```
✅ Passing (green)
❌ Failing (red)
```

Click the badge to jump to the latest workflow run.

---

## Adding the Build Badge

Add this to the top of your `README.md`:

```markdown
[![Build Status](https://github.com/YOUR-USERNAME/YOUR-REPO/actions/workflows/build.yml/badge.svg)](https://github.com/YOUR-USERNAME/YOUR-REPO/actions)
```

Replace:

- `YOUR-USERNAME` with your GitHub username
- `YOUR-REPO` with your repository name

For example, our repo:

```markdown
[![Build Status](https://github.com/elderdo/MvcConsoleExampleApp/actions/workflows/build.yml/badge.svg)](https://github.com/elderdo/MvcConsoleExampleApp/actions)
```

---

## Common Workflow Customizations

### Add Multiple .NET Versions

Test against multiple .NET versions:

```yaml
jobs:
  build:
    runs-on: ubuntu-latest
    strategy:
      matrix:
        dotnet-version: ["7.0.x", "8.0.x", "11.0.x"]

    steps:
      - uses: actions/checkout@v4

      - name: Setup .NET ${{ matrix.dotnet-version }}
        uses: actions/setup-dotnet@v4
        with:
          dotnet-version: ${{ matrix.dotnet-version }}

    # ... rest of steps
```

This runs the entire workflow 3 times, once for each .NET version.

### Run Only on Main Branch

```yaml
on:
  push:
    branches: [main]
```

### Add Code Coverage

If you use a code coverage tool like Codecov:

```yaml
- name: Publish code coverage
  uses: codecov/codecov-action@v3
  with:
    file: ./coverage.xml
```

### Run on Schedule (Nightly Builds)

```yaml
on:
  schedule:
    - cron: "0 2 * * *" # Every day at 2 AM UTC
```

### Run Only on Windows

```yaml
runs-on: windows-latest
```

---

## Troubleshooting

### "Build Failed" but Works Locally

**Possible causes:**

1. **Different .NET version** – Your local .NET differs from the workflow
   - Fix: Update `dotnet-version` in workflow to match

2. **NuGet package not found** – A package might not exist on the build machine
   - Fix: Check `.csproj` files for version mismatches

3. **Environment variable missing** – Local env var isn't available
   - Fix: Set it in the workflow with `env:` section

4. **Case-sensitive file paths** – Windows is case-insensitive; Linux isn't
   - Fix: Ensure file paths match case exactly

### Workflow Doesn't Run

**Check:**

1. Is the file at `.github/workflows/build.yml` (at repository root)?
2. Is the YAML syntax correct? (Use an online YAML validator)
3. Did you push the file? (Check GitHub to verify)
4. Is the branch in the `on.push.branches` list?

### "dotnet not found" Error

**Solution:** Ensure you have this step before build:

```yaml
- name: Setup .NET
  uses: actions/setup-dotnet@v4
  with:
    dotnet-version: "11.0.x"
```

### "NuGet restore failed"

**Possible causes:**

- Private NuGet feed requires authentication
- Corrupted `packages.lock.json`

**Solution:** Add authentication:

```yaml
- name: Setup NuGet
  uses: NuGet/setup-nuget@v1
  with:
    nuget-version: "latest"

- name: Restore dependencies
  run: nuget restore
  env:
    NUGET_AUTH_TOKEN: ${{ secrets.GITHUB_TOKEN }}
```

---

## Next Steps

1. **Copy the workflow** to your own project
2. **Push and test** – Make sure it passes
3. **Add the badge** to your README
4. **Customize as needed** – Add more steps, change branches, etc.
5. **Share with your team** – Everyone benefits from automated testing!

---

## Learn More

- **Official GitHub Actions Docs:** https://docs.github.com/en/actions
- **Workflow Syntax:** https://docs.github.com/en/actions/using-workflows/workflow-syntax-for-github-actions
- **.NET in GitHub Actions:** https://github.com/actions/setup-dotnet

---

### Happy building! 🚀\*\*
