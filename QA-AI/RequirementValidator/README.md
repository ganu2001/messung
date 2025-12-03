# RequirementValidator - Automated Requirement Validation System

This is an **automated system** (not just a process) that enforces requirement validation, impact analysis, and test coverage through code.

## 🎯 What It Does

**Automatically:**
- ✅ Tracks requirements and their implementation
- ✅ Validates that requirements are properly implemented
- ✅ Analyzes impact of code changes
- ✅ Checks test coverage
- ✅ Enforces quality gates before commits/PRs

## 🚀 Quick Start

### 1. Create a Requirement

```bash
RequirementValidator create "User Login" "Implement user authentication" "User can login" "User can logout" "Session expires after timeout"
```

This creates `docs/requirements/REQ-001.json`

### 2. Link Files to Requirement

In your code, add requirement ID in comments:
```csharp
// REQ-001: User authentication feature
public class UserManager
{
    // ...
}
```

Or link manually:
```bash
RequirementValidator link REQ-001 XMPS2000\UserManager.cs
RequirementValidator link REQ-001 XMPS2000.UnitTests\UserManagerTests.cs --test
```

### 3. Validate Requirement

```bash
RequirementValidator validate REQ-001
```

**Output:**
```
Validation Result for REQ-001:
============================================================
✅ VALIDATION PASSED

Test Coverage: 85.0%
Acceptance Criteria: 3/3 met
Impact Analysis: ✅ Done
```

### 4. Analyze Impact

```bash
RequirementValidator analyze-impact XMPS2000\frmMain.cs
```

**Output:**
```
Impact Analysis for: XMPS2000\frmMain.cs
============================================================
Risk Level: Medium

⚠️  Components that use this code (5):
   - XMPS2000\frmStartup.cs (Uses class)
   - XMPS2000\Program.cs (Calls method InitializeComponent)
   ...
```

### 5. Validate Changed Files (Pre-commit)

```bash
RequirementValidator validate-changes XMPS2000\frmMain.cs XMPS2000\UserManager.cs
```

## 🔧 Integration with Pre-Commit Hook

Update your pre-commit hook to include requirement validation:

```powershell
# In .git/hooks/pre-commit or scripts/pre-commit-checks.ps1

# Get changed files
$changedFiles = git diff --cached --name-only --diff-filter=ACM | Where-Object { $_ -match '\.cs$' }

if ($changedFiles) {
    # Validate requirements
    & scripts\validate-requirement-precommit.ps1 -ChangedFiles $changedFiles
    
    if ($LASTEXITCODE -ne 0) {
        exit 1
    }
}
```

## 📋 Commands

### Create Requirement
```bash
RequirementValidator create <title> <description> [ac1] [ac2]...
```

### Validate Requirement
```bash
RequirementValidator validate <requirement-id>
```

### Validate All Requirements
```bash
RequirementValidator validate-all
```

### Validate Changed Files
```bash
RequirementValidator validate-changes <file1> [file2]...
```

### Analyze Impact
```bash
RequirementValidator analyze-impact <file-path>
```

### Link File to Requirement
```bash
RequirementValidator link <requirement-id> <file-path> [--test]
```

### Show Status
```bash
RequirementValidator status
```

## 🏗️ Architecture

### Components

1. **RequirementTracker** - Manages requirements (create, load, link files)
2. **RequirementValidatorService** - Validates requirement implementation
3. **ImpactAnalyzerService** - Analyzes impact of changes
4. **TestCoverageValidator** - Validates test coverage
5. **DependencyAnalyzer** - Analyzes code dependencies

### Data Storage

Requirements are stored as JSON files in `docs/requirements/`:
- `REQ-001.json`
- `REQ-002.json`
- etc.

Each requirement file contains:
- Requirement details
- Acceptance criteria
- Linked implementation files
- Linked test files
- Test coverage
- Impact analysis

## 🔄 Workflow

### Developer Workflow

1. **Get requirement** → Create in system:
   ```bash
   RequirementValidator create "Feature Name" "Description" "AC1" "AC2"
   ```

2. **Start coding** → Link files as you create them:
   ```csharp
   // REQ-001: Feature Name
   public class MyClass { }
   ```

3. **Before commit** → System automatically validates:
   - Requirement is linked
   - Test coverage meets threshold
   - Impact analysis done
   - Acceptance criteria met

4. **If validation fails** → Fix issues before commit

### Automated Validation

The system automatically:
- ✅ Detects requirement IDs in code comments
- ✅ Links files to requirements
- ✅ Validates test coverage
- ✅ Checks impact analysis
- ✅ Enforces quality gates

## 📊 Validation Rules

### Requirements
- ✅ Requirement must exist
- ✅ Must have implementation files
- ✅ Must have test files
- ✅ Test coverage must be ≥ 80%
- ✅ Impact analysis must be done
- ✅ Acceptance criteria must be met

### Impact Analysis
- ✅ Identifies reverse dependencies
- ✅ Identifies affected features
- ✅ Assesses risk level
- ✅ Suggests regression tests

## 🎯 Benefits

**Automated Enforcement:**
- No manual process to follow
- System enforces rules automatically
- Can't commit without validation

**Visibility:**
- See requirement status
- Track implementation progress
- Monitor test coverage

**Quality:**
- Ensures requirements are met
- Prevents breaking changes
- Ensures test coverage

## 🔗 Integration Points

### Pre-Commit Hook
- Validates requirements before commit
- Blocks commit if validation fails

### CI/CD Pipeline
- Validates all requirements
- Generates reports
- Fails build if validation fails

### IDE Integration
- Can be called from Visual Studio
- Shows validation results
- Highlights issues

## 📝 Example Workflow

```bash
# 1. Create requirement
RequirementValidator create "Add User Login" "Implement authentication" "User can login" "User can logout"

# Output: ✅ Requirement created: REQ-001

# 2. Code implementation (add comment in code)
// REQ-001: Add User Login
public class UserManager { }

# 3. Create tests
// REQ-001: Add User Login
public class UserManagerTests { }

# 4. Validate
RequirementValidator validate REQ-001

# Output: ✅ VALIDATION PASSED

# 5. Analyze impact
RequirementValidator analyze-impact XMPS2000\UserManager.cs

# 6. Commit (pre-commit hook validates automatically)
git commit -m "REQ-001: Add user login"
```

## 🛠️ Configuration

Edit `App.config`:
```xml
<appSettings>
    <add key="RequirementsPath" value="docs/requirements" />
    <add key="RequirementPrefix" value="REQ-" />
    <add key="MinTestCoverage" value="80" />
</appSettings>
```

## 📚 Next Steps

1. Build the project
2. Create your first requirement
3. Integrate with pre-commit hook
4. Start using in your workflow

---

**This is a SYSTEM, not a process** - it enforces quality automatically through code!

