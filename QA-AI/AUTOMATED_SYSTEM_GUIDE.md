# Automated Requirement Validation System - Complete Guide

This is a **CODE-BASED SYSTEM** (not a manual process) that automatically enforces requirement validation, impact analysis, and test coverage.

## 🎯 What Makes This a System (Not a Process)

### ❌ Manual Process (Hard to Maintain)
- Developer fills out templates
- Manual checklist
- Human remembers to do it
- Easy to skip

### ✅ Automated System (Easy to Maintain)
- **Code enforces rules automatically**
- **Can't commit without validation**
- **System tracks everything**
- **No manual steps required**

---

## 🏗️ System Architecture

```
┌─────────────────────────────────────────────────────────┐
│  RequirementValidator (Core System)                     │
│  - RequirementTracker: Manages requirements             │
│  - RequirementValidatorService: Validates requirements  │
│  - ImpactAnalyzerService: Analyzes impact               │
│  - TestCoverageValidator: Checks coverage               │
│  - DependencyAnalyzer: Maps dependencies                │
└─────────────────────────────────────────────────────────┘
                    ↓
┌─────────────────────────────────────────────────────────┐
│  Integration Points                                      │
│  - Pre-commit hooks (automatic validation)              │
│  - CI/CD pipelines (automatic checks)                   │
│  - Command-line tool (manual validation)                │
└─────────────────────────────────────────────────────────┘
                    ↓
┌─────────────────────────────────────────────────────────┐
│  Data Storage                                            │
│  - docs/requirements/*.json (requirement files)         │
│  - Automatic tracking in code comments                  │
└─────────────────────────────────────────────────────────┘
```

---

## 🚀 Quick Start

### Step 1: Build the System

```bash
# Build RequirementValidator
dotnet build QA-AI/RequirementValidator/RequirementValidator.csproj
```

### Step 2: Create Your First Requirement

```bash
cd QA-AI/RequirementValidator/bin/Debug
RequirementValidator create "User Login" "Implement user authentication" "User can login" "User can logout"
```

**Output:**
```
✅ Requirement created: REQ-001
   Title: User Login
   File: docs/requirements/REQ-001.json
```

### Step 3: Code with Requirement Link

In your code, add the requirement ID:

```csharp
// REQ-001: User Login
public class UserManager
{
    public bool Login(string username, string password)
    {
        // Implementation
    }
}
```

**The system automatically detects this!**

### Step 4: Create Tests

```csharp
// REQ-001: User Login
public class UserManagerTests
{
    [Fact]
    public void Login_ValidCredentials_ReturnsTrue()
    {
        // Test implementation
    }
}
```

### Step 5: Validate (Automatic or Manual)

**Manual:**
```bash
RequirementValidator validate REQ-001
```

**Automatic (pre-commit hook):**
```bash
git commit -m "REQ-001: Add user login"
# System automatically validates before commit
```

---

## 🔧 System Components

### 1. RequirementTracker

**What it does:**
- Creates and manages requirements
- Links files to requirements
- Tracks requirement status

**How to use:**
```bash
# Create requirement
RequirementValidator create "Title" "Description" "AC1" "AC2"

# Link file
RequirementValidator link REQ-001 XMPS2000\UserManager.cs

# System automatically finds REQ-001 in code comments
```

### 2. RequirementValidatorService

**What it does:**
- Validates requirement implementation
- Checks test coverage
- Verifies acceptance criteria
- Enforces quality gates

**Automatic validation:**
- Runs on pre-commit
- Runs in CI/CD
- Can't be skipped

### 3. ImpactAnalyzerService

**What it does:**
- Analyzes code dependencies
- Finds what might break
- Assesses risk level
- Suggests regression tests

**How to use:**
```bash
RequirementValidator analyze-impact XMPS2000\frmMain.cs
```

**Output:**
```
Risk Level: Medium
⚠️  Components that use this code (5):
   - XMPS2000\frmStartup.cs (Uses class)
   ...
```

### 4. TestCoverageValidator

**What it does:**
- Calculates test coverage
- Validates coverage threshold (80%)
- Links tests to requirements

**Automatic:**
- Runs during validation
- Blocks commit if coverage < 80%

### 5. DependencyAnalyzer

**What it does:**
- Maps code dependencies
- Finds reverse dependencies
- Identifies affected components

**Automatic:**
- Runs during impact analysis
- Integrated with ImpactAnalyzerService

---

## 🔄 Automated Workflows

### Workflow 1: Pre-Commit Validation

**Setup:**
```powershell
# Update .git/hooks/pre-commit or scripts/pre-commit-checks.ps1
$changedFiles = git diff --cached --name-only --diff-filter=ACM | Where-Object { $_ -match '\.cs$' }
if ($changedFiles) {
    & scripts\validate-requirement-precommit.ps1 -ChangedFiles $changedFiles
    if ($LASTEXITCODE -ne 0) { exit 1 }
}
```

**What happens:**
1. Developer commits code
2. System detects changed files
3. System finds requirements for changed files
4. System validates requirements
5. **If validation fails → Commit blocked**
6. **If validation passes → Commit allowed**

### Workflow 2: CI/CD Integration

**Azure DevOps / GitHub Actions:**
```yaml
- task: DotNetCoreCLI@2
  displayName: 'Validate Requirements'
  inputs:
    command: 'run'
    projects: 'QA-AI/RequirementValidator/RequirementValidator.csproj'
    arguments: 'validate-all'
```

**What happens:**
1. Code is pushed
2. CI/CD pipeline runs
3. System validates all requirements
4. **If validation fails → Build fails**
5. **If validation passes → Build continues**

### Workflow 3: Developer Workflow

**Automatic:**
1. Developer adds requirement ID in code: `// REQ-001: Feature`
2. System automatically links file to requirement
3. Developer commits
4. System validates automatically
5. Developer gets feedback immediately

**No manual steps required!**

---

## 📊 System Features

### Automatic Detection
- ✅ Finds requirement IDs in code comments
- ✅ Links files to requirements automatically
- ✅ Tracks implementation progress

### Automatic Validation
- ✅ Validates before commit (can't skip)
- ✅ Validates in CI/CD (can't skip)
- ✅ Enforces quality gates

### Automatic Tracking
- ✅ Tracks requirement status
- ✅ Tracks test coverage
- ✅ Tracks impact analysis

### Automatic Reporting
- ✅ Shows validation results
- ✅ Shows impact analysis
- ✅ Shows coverage reports

---

## 🎯 Key Benefits

### 1. No Manual Process
- System enforces automatically
- Can't skip validation
- No templates to fill

### 2. Always Up-to-Date
- System tracks everything
- Automatic updates
- Real-time status

### 3. Enforced Quality
- Can't commit without validation
- Can't merge without checks
- Quality gates are automatic

### 4. Easy to Maintain
- Code-based (not process-based)
- Version controlled
- Can be improved over time

---

## 📝 Example: Complete Workflow

### Scenario: Adding a new feature

**1. Create requirement (one-time setup):**
```bash
RequirementValidator create "Add Export Feature" "Export data to CSV" "User can export" "Export includes all columns"
# Output: ✅ Requirement created: REQ-002
```

**2. Code implementation:**
```csharp
// REQ-002: Add Export Feature
public class DataExporter
{
    public void ExportToCsv(string filePath)
    {
        // Implementation
    }
}
```

**3. Create tests:**
```csharp
// REQ-002: Add Export Feature
public class DataExporterTests
{
    [Fact]
    public void ExportToCsv_ValidData_ExportsSuccessfully()
    {
        // Test
    }
}
```

**4. Analyze impact:**
```bash
RequirementValidator analyze-impact XMPS2000\DataExporter.cs
# System shows what might be affected
```

**5. Commit (automatic validation):**
```bash
git add .
git commit -m "REQ-002: Add export feature"
# System automatically:
# - Finds REQ-002 in code
# - Links files to requirement
# - Validates requirement
# - Checks test coverage
# - Analyzes impact
# - Blocks commit if validation fails
```

**6. If validation fails:**
```
❌ Requirement validation failed!
   [LOW_COVERAGE] Test coverage is 65.0%, minimum required is 80%
   [NO_IMPACT_ANALYSIS] Impact analysis has not been performed

Please fix issues before committing.
```

**7. Fix issues and commit again:**
```bash
# Add more tests to reach 80% coverage
# Run impact analysis
git commit -m "REQ-002: Add export feature"
# ✅ Validation passes, commit succeeds
```

---

## 🔗 Integration with Existing Tools

### Works with ChangeDetector
```bash
# ChangeDetector finds changed files
ChangeDetector.exe --staged --output changes.json

# RequirementValidator validates requirements for changed files
RequirementValidator validate-changes $(cat changes.json | jq -r '.[].FilePath')
```

### Works with CodeAnalyzer
```bash
# CodeAnalyzer analyzes code structure
CodeAnalyzer.exe --file XMPS2000\frmMain.cs

# RequirementValidator uses analysis for impact assessment
RequirementValidator analyze-impact XMPS2000\frmMain.cs
```

---

## 🛠️ Configuration

**Edit `RequirementValidator/App.config`:**
```xml
<appSettings>
    <add key="RequirementsPath" value="docs/requirements" />
    <add key="RequirementPrefix" value="REQ-" />
    <add key="MinTestCoverage" value="80" />
</appSettings>
```

---

## 📚 Next Steps

1. **Build the system:**
   ```bash
   dotnet build QA-AI/RequirementValidator/RequirementValidator.csproj
   ```

2. **Create your first requirement:**
   ```bash
   RequirementValidator create "Your Feature" "Description" "AC1"
   ```

3. **Integrate with pre-commit:**
   - Update pre-commit hook
   - Test validation

4. **Start using:**
   - Add requirement IDs in code
   - System handles the rest automatically

---

## 🎓 Summary

**This is a SYSTEM, not a process:**
- ✅ Code enforces rules
- ✅ Automatic validation
- ✅ Can't be skipped
- ✅ Easy to maintain
- ✅ Improves over time

**No manual templates, no checklists, no processes to remember - just code that works automatically!**

