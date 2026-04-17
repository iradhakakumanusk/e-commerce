# Steps to publish on GitHub

## 1. Create GitHub Repository
- Go to [GitHub](https://github.com/new)
- Create a new repository named `E-commerce`
- Choose Public or Private
- Do NOT initialize with README, .gitignore, or license

## 2. Push to GitHub

```bash
# Navigate to project directory
cd E-commerce

# Initialize git (if not already done)
git init

# Add all files
git add .

# Initial commit
git commit -m "Initial commit: Real-time .NET backend with SignalR"

# Add remote repository
git remote add origin https://github.com/yourusername/E-commerce.git

# Rename branch to main (if needed)
git branch -M main

# Push to GitHub
git push -u origin main
```

## 3. Update Configuration

Before publishing, update these files with your information:
- `README.md` - Update repository URL and author info
- `E-commerce.csproj` - Update author and repository URL
- `.github/workflows/dotnet.yml` - Verify .NET version

## 4. Configure GitHub Settings

- Enable Actions (if not already enabled)
- Set up branch protection for `main` branch
- Configure environments for deployment (optional)

## 5. GitHub Actions

The workflow in `.github/workflows/dotnet.yml` will:
- Build on push to main/develop
- Run tests
- Publish artifacts on successful main build

## 6. Additional Setup (Optional)

### Add License
```bash
# MIT License (recommended)
wget https://raw.githubusercontent.com/github/choosealicense.com/gh-pages/_licenses/mit.txt -O LICENSE
git add LICENSE
git commit -m "Add MIT License"
git push
```

### Create Issue Templates
Add `.github/ISSUE_TEMPLATE/` for bug reports and feature requests

### Add Contributing Guidelines
Create `CONTRIBUTING.md` with contribution guidelines

## 7. Deployment Options

### Docker Deployment
Create `Dockerfile` for containerization

### Azure App Service
Configure for automatic deployment from GitHub

### GitHub Pages
Set up documentation site (optional)
