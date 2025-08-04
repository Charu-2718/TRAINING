## Prerequisites

- **Git installed on your system**  
  ![alt text](images/image1.png)

- **GitHub account created**  
  ![alt text](image-75.png)

- **Text editor/IDE of choice**  
  ![alt text](images/image3.png)

---

## Section 1

### Task 1.1: Environment Setup & Configuration

- **Setup Git Bash/Terminal**  
  ![alt text](images/image5.png)

- **Repository Creation**  
  ![alt text](images/image4.png)  
  ![alt text](images/image.png)

---

### Task 1.2: Basic File Operations

- **Create and Commit Files**  
  ![alt text](image.png)  
  ![alt text](image-1.png)  
  ![alt text](image-2.png)  
  ![alt text](image-3.png)

- **Practice Staging**  
  ![alt text](image-4.png)  
  ![alt text](image-6.png)  
  ![alt text](image-7.png)  
  ![alt text](image-8.png)  
  ![alt text](image-9.png)

---

### Task 1.3: History and Undoing Changes

- `git log`  
  ![alt text](image-10.png)

- `git log --oneline`  
  ![alt text](image-11.png)

- `git log --graph`  
  ![alt text](image-12.png)

- `git log --decorate`  
  ![alt text](image-13.png)

> The difference between `git log` and `git log --decorate` is that the latter shows branches and tags that point to a particular commit.

- **Timeline**  
  ![alt text](timeline.drawio.png)

- **Git Revert**  
  ![alt text](image-14.png)

- **Git Reset**  
  ![alt text](image-15.png)

---

### Task 1.4: File Management

- **.gitignore**  
  ![alt text](image-16.png)

- **File Removal**  
  ![alt text](image-17.png)

---

### Task 1.5: Challenge

- **Git Cheat Sheet**  
  [Link Text](git_cheatsheet.md)

---

## Section 2

### Task 2.1: Branch Creation & Management

- **Create Feature Branches**  
  ![alt text](image-18.png)

- **Work on Different Features**  
  ![alt text](image-19.png)  
  ![alt text](image-20.png)

- **Checking Branches (local, remote, all)**  
  ![alt text](image-21.png)

---

### Task 2.2: Branching

- **Create Branch from Specific Commit**  
  ![alt text](image-22.png)

- **Branch Naming Conventions**  
  ![alt text](image-23.png)  
  ![alt text](image-24.png)

---

### Task 2.3: Merging Strategies

- **Merge with Linear History**  
  ![alt text](image-25.png)  
  ![alt text](image-26.png)

- **Three-way Merges**  
  ![alt text](image-27.png)

---

### Task 2.4: Merge Conflict Resolution

- **Solved using Merge Editor**  
  ![alt text](image-28.png)

- **Solved using CLI**  
  ![alt text](image-29.png)  
  ![alt text](image-30.png)

- **Final Conflict Resolution with Messages**  
  ![alt text](image-31.png)

---

### Task 2.5: Challenge

#### When to Create Branches

| Branch Type    | When to Create                                                     |
|----------------|---------------------------------------------------------------------|
| `feature/*`    | For new features or enhancements                                    |
| `bugfix/*`     | When fixing bugs in development or testing                          |
| `hotfix/*`     | For urgent fixes to production issues                               |
| `release/*`    | When preparing a release version with final testing & documentation |
| `experiment/*` | For R&D, proof-of-concepts, or exploratory features                 |
| `task/*`       | For small tasks like refactoring, code style changes, or doc updates|

- Branches must be short-lived and merged back as soon as their purpose is fulfilled.

#### Naming Conventions

| Branch Type | Example                          |
|-------------|----------------------------------|
| `feature/`  | `feature/123-user-authentication`|
| `bugfix/`   | `bugfix/456-fix-login-error`     |
| `hotfix/`   | `hotfix/001-patch-payment-api`   |
| `release/`  | `release/v1.2.0`                 |
| `task/`     | `task/789-update-readme`         |

- Use lowercase, hyphens for word separation, and refer to issue/ticket IDs if available.

#### Merge Strategies

| Target Branch | Allowed Sources     | Merge Type       | Rule/Approver   |
|---------------|---------------------|------------------|-----------------|
| `main`        | `release`, `hotfix` | Squash Merge     | PR + Review     |
| `develop`     | `feature`, `bugfix` | Squash Merge     | PR + Review     |
| `release`     | `develop`           | Merge Commit     | PR + QA         |
| `hotfix`      | Direct from fix     | Rebase/Merge     | PR + Urgent     |
| `feature/`    | Personal/local use  | --               | --              |

---

## Section 3: Remote Repositories & GitHub Integration

### Task 3.1: GitHub Repository Setup

- **Create Remote Repository**  
  ![alt text](image-32.png)  
  ![alt text](image-33.png)

- **Remote Operations**  
  ![alt text](image-35.png)

#### Origin vs Upstream

| Aspect         | Origin                                              | Upstream                                             |
|----------------|-----------------------------------------------------|------------------------------------------------------|
| Definition     | Remote repo you cloned from or created              | Original repo from which a fork was made             |
| Owner          | You or your organization                            | Someone else (e.g., project maintainer)              |
| Default Name   | Yes (from `git clone`)                              | No (must be added manually)                          |
| Purpose        | For pushing/pulling your own changes                | For syncing changes from source                      |
| Common Use     | Daily development                                   | Keeping fork updated                                 |
| Git Command    | `git push origin main`                              | `git fetch upstream`                                 |

---

### Task 3.2: Cloning & Forking

- **Clone Operations**  
  ![alt text](image-38.png)  
  ![alt text](image-39.png)  
  ![alt text](image-40.png)

- **Fork Public Repository**  
  ![alt text](image-36.png)  
  ![alt text](image-37.png)

---

### Task 3.3: Collaboration Simulation

- **Multi-device Workflow**  
  ![alt text](image-41.png)  
  ![alt text](image-42.png)

#### Fetch vs Pull

- `git fetch`: Updates remote tracking branches only.  
- `git pull`: Fetch + Merge into local branch.  
  ![alt text](image-43.png)  
  ![alt text](image-44.png)

---

### Task 3.4: Pull Request Workflow

- **Create Pull Requests**  
  ![alt text](image-47.png)  
  ![alt text](image-45.png)  
  ![alt text](image-46.png)  
  ![alt text](image-48.png)

#### Pull Request Etiquette

1. **Write Meaningful PR Descriptions**
   - Explain the purpose of the PR.
   - Summarize changes.
   - Link related issues (e.g., `Closes #101`).

2. **Add Labels and Assignees**
   - Use labels like `bug`, `enhancement`, `documentation`.
   - Assign reviewers to keep track.

3. **Comment on Code**
   - Go to "Files changed"
   - Click `+` to leave inline comments.

---

### Task 3.5: Challenge

- **Fake GitHub Account for PR Testing**  
  ![alt text](image-49.png)

- **Forked from Real Account**  
  ![alt text](image-50.png)

- **Cloned and Worked on Repository**  
  ![alt text](image-51.png)  
  ![alt text](image-52.png)

- **Raised Pull Request**  
  ![alt text](image-53.png)  
  ![alt text](image-54.png)  
  ![alt text](image-55.png)
---

## Section 4

### Task 4.1: Git Rebase

- **Interactive Rebase**  
  Created a feature branch and made commits.  
  ![alt text](image-60.png)  
  ![alt text](image-61.png)

#### Rebase vs Merge

| Criteria               | Rebase                              | Merge                                 |
|------------------------|-------------------------------------|----------------------------------------|
| History Cleanliness    | Cleaner, linear history             | Preserves complete branch structure    |
| Conflict Management    | Can surface conflicts during rebase | Conflicts may only appear during merge |
| Team Collaboration     | Avoid rebasing shared branches      | Safer when working with others         |
| Local Branches         | Good for cleaning up before pushing | Can clutter with merge commits         |
| Audit / Traceability   | May rewrite commit history          | Keeps original timeline intact         |
| Use When               | You want clean history              | You want to preserve full branch paths |

- **Post-Rebase History**  
  ![alt text](image-62.png)

---

### Task 4.2: Git Aliases & Productivity

- **Create Useful Aliases**  
  ![alt text](image-56.png)  
  ![alt text](image-57.png)  
  ![alt text](image-58.png)  
  ![alt text](image-59.png)

---

## Section 5

### Task 5.1: Large Repository Management

- **Simulate Large Project**  
  ![alt text](image-63.png)  
  ![alt text](image-64.png)

- **Repository Maintenance**
  - `git gc`: Compress file history and remove unnecessary files  
    ![alt text](image-65.png)
  - `git prune`: Remove unreachable Git objects  
    ![alt text](image-66.png)

---

### Task 5.2: Team Collaboration Scenario

- Multi-contributor simulation
  ![alt text](image-76.png)  
  ![alt text](<image (1).png>)
  ![alt text](<image (2).png>)
  ![alt text](<image (3).png>)
  ![alt text](<image (4).png>)
  ![alt text](<image (5).png>)
  ![alt text](<image (6).png>)
  ![alt text](image.jpg)

---

## Section 6: Troubleshooting & Problem Solving

### Task 6.1: Common Git Problems

- **Detached HEAD**  
  - Issue: HEAD points to a commit, not a branch  
  - Solution:  
    ![alt text](image-67.png)

- **Committed Sensitive Information**  
  - Problem: Secret added in commit  
  - Solution:  
    ![alt text](image-68.png)  
    ![alt text](image-69.png)

- **Lost Commits**  
  - Used `git reset --hard`  
  - Recovered using `git reflog`  
    ![alt text](image-70.png)

- **Other Troubleshooting**  
  ![alt text](image-71.png)

---

### Task 6.2: Data Recovery & Forensics

- **Commit Recovery**  
  ![alt text](image-72.png)

- **File History Analysis**  
  - `git blame`: Line-by-line authorship  
    ![alt text](image-73.png)
  - `git log --follow`: Tracks file rename history  
  - `git show <commit-hash>`: Detailed commit info  
    ![alt text](image-74.png)

---
### Task 6.3: Security & Best Practices

#### Security Considerations
- Removed sensitive data using `filter-branch` and `BFG`.
- Enabled signed commits using GPG for verification.
- Avoided rebasing shared branches; used protected branches and PR reviews.

#### Best Practices
- Created essential documentation (`README`, `CONTRIBUTING`, etc.).
- Implemented team guidelines for commits, branching, and collaboration.
- Set up repository templates for consistent project structure.

---

## Task 6.4
##  Common Problems & Solutions

### 1. Detached HEAD State
**Issue**: You’re working on a specific commit, not a branch. Any new commits may be lost.

**Symptoms**:
- `HEAD detached at <commit-hash>`

**Solution**:
```bash
# Create a new branch from the current state
git checkout -b my-temporary-branch
```

---

### 2. Merge Conflicts
**Issue**: Git cannot automatically merge changes from different branches.

**Solution**:
```bash
# Identify conflicting files
git status

# Manually resolve conflicts in each file

# Mark resolved files
git add <filename>

# Finalize the merge
git commit
```

---

### 3. Merge Conflicts in Binary Files
**Issue**: Binary files (images, compiled files) cannot be merged automatically.

**Solution**:
```bash
# Choose your version
git checkout --ours <binary_file>   # Keep your version
git checkout --theirs <binary_file> # Use incoming changes

# Add and commit
git add <binary_file>
git commit -m "Resolve binary file conflict"
```

---

### 4. Accidentally Committed Sensitive Data
**Issue**: Secret keys or credentials were committed and pushed.

**Solution using `BFG Repo-Cleaner`**:
```bash
# Replace or delete sensitive data
bfg --delete-files ".env"
# OR
bfg --replace-text passwords.txt

# Cleanup history
git reflog expire --expire=now --all
git gc --prune=now --aggressive

# Force push cleaned repo
git push --force
```

---

### 5. Lost Commits
**Issue**: You made commits that are now missing.

**Solution**:
```bash
# Look at the reflog
git reflog

# Find the lost commit hash and recover it
git checkout -b recovered-branch <commit-hash>
```

---

### 6. Accidentally Deleted a Branch
**Issue**: You deleted a branch with unmerged changes.

**Solution**:
```bash
# Try to recover using reflog
git reflog

# Find the commit hash and recreate the branch
git checkout -b recovered-branch <commit-hash>
```

---

##  Emergency Recovery Procedures

### Recover Uncommitted Changes
```bash
# Recover unstaged changes
git fsck --lost-found

# Or check the stash
git stash list
git stash apply stash@{0}
```

---

### Undo Last Commit (Without Deleting Changes)
```bash
git reset --soft HEAD~1
```

---

### Completely Remove Last Commit (Irreversible)
```bash
git reset --hard HEAD~1
```

---

### Restore Deleted File
```bash
git checkout HEAD -- path/to/file
```

---

##  Performance Optimization Tips

### 1. Use `.gitignore` Wisely
Avoid tracking unnecessary files:
```
node_modules/
*.log
.DS_Store
```

---

### 2. Prune Unnecessary Data
```bash
git gc --prune=now --aggressive
```

---

### 3. Shallow Clone Large Repos
```bash
git clone --depth 1 <repo-url>
```

---

### 4. Avoid Rewriting History in Shared Branches
Use `git rebase` only in local or feature branches to reduce complexity.

---

##  Security Best Practices

### 1. Never Commit Secrets
Use environment variables or secret managers.

### 2. Audit Git History
```bash
git log -S 'password'  # Search for sensitive strings
```

### 3. Enable 2FA on Git Hosting Services
GitHub, GitLab, and Bitbucket all support 2FA.

### 4. Use SSH Over HTTPS
```bash
# Example SSH clone
git@github.com:user/repo.git
```

### 5. Sign Your Commits
```bash
# Configure GPG key
git config --global user.signingkey <your-gpg-key>
git commit -S -m "Signed commit"
```
---

## Section 7: 

---

## Deliverables

## 1. Progress Report

### What I Learned and Accomplished

####  Section 1: Foundation & Local Repository
- Installed and configured Git with my name, email, and editor preferences.
- Created and initialized a project folder `git_learning` with the required structure.
- Learned file operations: creating, editing, staging, committing with meaningful messages.
- Explored `git status`, `git diff`, and commit history using `git log`, `--oneline`, `--graph`.
- Practiced undoing changes with `git revert` and `git reset`, and understood the differences:
  - `revert` creates a new commit to reverse changes.
  - `reset` alters commit history and can be destructive if not handled carefully.
- Managed ignored files via `.gitignore` and practiced cleaning up untracked files.

####  Section 2: Branching & Merging Mastery
- Created multiple feature and bugfix branches using naming conventions.
- Practiced switching between branches, making independent changes, and using `git branch -a`.
- Learned to create branches from older commits and renamed/deleted branches.
- Performed merges and resolved conflicts manually using both command line and VS Code.
- Documented branching strategies and visualized the project’s branching model.

####  Section 3: GitHub Integration
- Created and linked local repo with GitHub.
- Pushed all branches, cloned repos, and understood origin vs upstream.
- Forked an open-source project and made contributions.
- Simulated collaboration with a second GitHub account, practiced pull requests and reviews.

####  Section 4: Rebase
- Used `git rebase -i` to squash, reword, reorder commits.
- Compared `merge` vs `rebase` histories and understood when to use each.

####  Section 5: Large Repository Management
- Created a complex project structure and managed large file tracking with `.gitignore`.
- Practiced staging changes selectively (`git add -p`) and cleanup (`git gc`, `git prune`, `git fsck`).

####  Section 6: Troubleshooting & Problem Solving
- Simulated detached HEAD state, merge conflicts in binaries, and accidental commit of sensitive data.
- Used `git reflog` and `git bisect` for recovery and debugging.
- Practiced file history tracking with `git blame`, `git show`, and `git log --follow`.

####  Section 7: Final Project
- Built a demo project demonstrating all Git workflows.
- Practiced a proper code review process and created documentation and visual workflow diagrams.

---

## 2. Command Log

| Command | Description |
|---------|-------------|
| `git config --global user.name "Your Name"` | Set global Git username |
| `git config --global user.email "you@example.com"` | Set global Git email |
| `git config --global core.editor "code --wait"` | Set VS Code as Git editor |
| `git init` | Initialize a local Git repository |
| `git add <file>` | Stage file for commit |
| `git commit -m "Message"` | Commit staged changes |
| `git status` | Show working tree status |
| `git diff` | Show unstaged changes |
| `git log --oneline --graph --decorate` | View simplified commit history |
| `git revert <commit>` | Create a new commit to undo |
| `git reset --soft|--mixed|--hard <commit>` | Reset to a previous state |
| `git rm <file>` | Remove a file from repo and stage the deletion |
| `git clean -n` | Show what would be deleted (dry run) |
| `git branch <name>` | Create new branch |
| `git checkout <branch>` | Switch branch |
| `git merge <branch>` | Merge branch into current |
| `git rebase -i HEAD~3` | Interactively rebase last 3 commits |
| `git remote add origin <url>` | Add remote repository |
| `git push -u origin main` | Push local repo to GitHub |
| `git fetch` | Download objects and refs |
| `git pull` | Fetch and merge changes |
| `git reflog` | Show history of all actions |
| `git bisect` | Binary search to find bad commit |
| `git fsck` | Verify repo’s integrity |
| `git gc` | Clean up unnecessary files |
| `git prune` | Remove unreachable objects |
| `git blame <file>` | Show last modification per line |
| `git show <commit>` | Show details of a specific commit |
| `git alias.st status` | Create alias for status |

---

## 3. Problem Log

| Issue | Solution |
|-------|----------|
| Detached HEAD while checking out commit | Created a temporary branch from that state |
| Merge conflict in `style.css` | Used VS Code merge editor to resolve |
| Accidentally committed `.env` | Added it to `.gitignore` and used `git filter-branch` to remove history |
| Lost commits after reset | Recovered using `git reflog` |
| Repository corruption after power failure | Ran `git fsck`, fixed broken refs |

---

## 4. Reflection

### Challenges Faced:
- **Rebasing** was initially confusing, especially when resolving conflicts during interactive rebase.
- **Recovering lost commits** tested my understanding of Git internals like `HEAD`, `refs`, and `reflog`.
- **Collaboration simulation** involved managing pull requests and forks which required careful syncing.

### Skills Mastered:
- Confident in managing complex Git repositories with branching, rebasing, and collaboration workflows.
- Developed the habit of meaningful commits and clean history.
- Gained experience in resolving merge conflicts using CLI and editor tools.
- Understood the real-world application of Git in team collaboration and large-scale projects.

---

