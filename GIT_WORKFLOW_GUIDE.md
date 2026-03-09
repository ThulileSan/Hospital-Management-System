# Hospital Management System - Git Workflow Guide

## Repository Information
- **GitHub Repository:** https://github.com/ThulileSan/Hospital-Management-System
- **Project:** Hospital Management System Backend API
- **Technology Stack:** .NET 8, Entity Framework Core, SQL Server Express, Clean Architecture

## Initial Setup (One-time)

### 1. Clone Repository (if not already done)
```bash
git clone https://github.com/ThulileSan/Hospital-Management-System.git
cd Hospital-Management-System
```

### 2. Set Git Configuration
```bash
git config user.name "Your Name"
git config user.email "your.email@example.com"
```

## Daily Workflow Commands

### 1. Check Current Status
```bash
git status
```
Shows modified, added, and untracked files.

### 2. Add Files to Staging
```bash
# Add all changes
git add .

# Add specific files
git add filename.cs

# Add specific folder
git add HospitalManagement.Domain/
```

### 3. Commit Changes
```bash
# Commit with descriptive message
git commit -m "Add Hospital Management System backend implementation

- Implemented Clean Architecture with Domain, Application, Infrastructure, API layers
- Added Patient, Doctor, Appointment, MedicalRecord, Prescription entities
- Created AutoMapper profiles for DTO mapping
- Set up Entity Framework with SQL Server Express
- Added comprehensive API controllers with Swagger documentation
- Implemented business rules and validation logic
- Created database migrations and setup documentation"
```

### 4. Push to GitHub
```bash
# Push to main branch
git push origin main

# Or if your default branch is master
git push origin master
```

## Current Commit - Hospital Management System

### Files to Commit:
```bash
# Check what will be committed
git status

# Expected files:
# - HospitalManagement.Domain/ (all entity and domain files)
# - HospitalManagement.Application/ (DTOs, UseCases, Mappings)
# - HospitalManagement.Infrastructure/ (DbContext, Repositories)
# - HospitalManagementApi/ (Controllers, Program.cs, appsettings.json)
# - DATABASE_SETUP_GUIDE.md
# - GIT_WORKFLOW_GUIDE.md
```

### Step-by-Step Commit Process:

#### Step 1: Navigate to Project Directory
```bash
cd C:\Projects\Telesure\User_inject\Prac\HospitalManagement
```

#### Step 2: Check Git Status
```bash
git status
```

#### Step 3: Add All Changes
```bash
git add .
```

#### Step 4: Commit with Detailed Message
```bash
git commit -m "Complete Hospital Management System backend implementation

Features implemented:
- Clean Architecture (Domain, Application, Infrastructure, API layers)
- Patient management with guardian support for minors
- Doctor and Department management
- Appointment scheduling with conflict detection
- Medical records and prescription tracking
- Audit logging for compliance
- AutoMapper profiles for entity-DTO mapping
- Entity Framework Core with SQL Server Express
- Comprehensive API documentation with Swagger
- Database setup and migration guides
- Business rule validation and error handling

Technical details:
- .NET 8 with ASP.NET Core Web API
- Entity Framework Core 8.0 with SQL Server
- Repository pattern with dependency injection
- CQRS-like use cases for business operations
- Serilog for structured logging
- Health checks and CORS configuration
- Production-ready architecture and patterns"
```

#### Step 5: Push to GitHub
```bash
git push origin main
```

## Branch Management

### Create Feature Branch
```bash
# Create and switch to new branch
git checkout -b feature/appointment-notifications

# Or using newer syntax
git switch -c feature/appointment-notifications
```

### Switch Between Branches
```bash
# Switch to main branch
git checkout main
git switch main

# Switch to feature branch
git checkout feature/appointment-notifications
git switch feature/appointment-notifications
```

### Merge Feature Branch
```bash
# Switch to main branch
git checkout main

# Merge feature branch
git merge feature/appointment-notifications

# Delete merged branch
git branch -d feature/appointment-notifications
```

## Common Git Commands

### View Commit History
```bash
# View commit log
git log

# View compact log
git log --oneline

# View last 5 commits
git log -5
```

### Undo Changes
```bash
# Discard unstaged changes
git checkout -- filename.cs

# Unstage files
git reset HEAD filename.cs

# Undo last commit (keep changes)
git reset --soft HEAD~1

# Undo last commit (discard changes)
git reset --hard HEAD~1
```

### Remote Repository Management
```bash
# View remote repositories
git remote -v

# Add remote repository
git remote add origin https://github.com/ThulileSan/Hospital-Management-System.git

# Update remote URL
git remote set-url origin https://github.com/ThulileSan/Hospital-Management-System.git
```

### Pull Latest Changes
```bash
# Pull from main branch
git pull origin main

# Pull and rebase
git pull --rebase origin main
```

## .gitignore Validation

Your current .gitignore is excellent and includes:
- ✅ Build outputs (`bin/`, `obj/`, `Debug/`, `Release/`)
- ✅ Log files (`[Ll]og/`, `[Ll]ogs/`)
- ✅ NuGet packages (`*.nupkg`, `*.snupkg`)
- ✅ Temporary files (`~$*`, `*~`)
- ✅ Test results (`TestResult.xml`, `nunit-*.xml`)
- ✅ MSBuild logs (`*.binlog`)

### Additional Recommendations (optional):
```gitignore
# Add these if needed
*.user
*.suo
.vs/
.vscode/
appsettings.Development.json
appsettings.Production.json
```

## Troubleshooting

### Issue: "Repository not found"
```bash
# Check remote URL
git remote -v

# Update remote URL if needed
git remote set-url origin https://github.com/ThulileSan/Hospital-Management-System.git
```

### Issue: "Permission denied"
```bash
# Use HTTPS with token or SSH key
# For HTTPS: Use personal access token as password
# For SSH: Set up SSH key in GitHub settings
```

### Issue: "Merge conflicts"
```bash
# View conflicted files
git status

# Edit files to resolve conflicts
# Look for <<<<<<< HEAD and >>>>>>> markers

# After resolving conflicts
git add .
git commit -m "Resolve merge conflicts"
```

### Issue: "Large files"
```bash
# If you have large files, use Git LFS
git lfs track "*.dll"
git lfs track "*.exe"
git add .gitattributes
```

## Best Practices

### Commit Messages
- Use present tense ("Add feature" not "Added feature")
- Keep first line under 50 characters
- Add detailed description after blank line
- Reference issue numbers if applicable

### Commit Frequency
- Commit early and often
- Each commit should represent a logical unit of work
- Don't commit broken code to main branch

### Branch Naming
- `feature/feature-name` - New features
- `bugfix/bug-description` - Bug fixes
- `hotfix/critical-fix` - Critical production fixes
- `docs/documentation-update` - Documentation changes

### File Organization
- Keep related changes in same commit
- Don't mix feature development with refactoring
- Separate database migrations into their own commits

## Quick Reference Card

```bash
# Daily workflow
git status                    # Check status
git add .                     # Stage all changes
git commit -m "message"       # Commit changes
git push origin main          # Push to GitHub

# Branch management
git checkout -b feature/name  # Create branch
git checkout main             # Switch to main
git merge feature/name        # Merge branch
git branch -d feature/name    # Delete branch

# Undo operations
git checkout -- file         # Discard changes
git reset HEAD file           # Unstage file
git reset --soft HEAD~1       # Undo last commit
```

---

**Last Updated:** March 2026  
**Repository:** https://github.com/ThulileSan/Hospital-Management-System  
**Project:** Hospital Management System Backend API
