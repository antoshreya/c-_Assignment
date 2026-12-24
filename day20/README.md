

A retail technology team ships weekly price-rule changes and must keep the main branch always deployable.

The team uses Git and GitHub for version control, collaboration, code reviews, bug fixing, and release management.

---

# Task 1: Fork and Clone the Repository

### Objective
Fork the original repository, clone it locally, configure the upstream remote, and synchronize the fork with the original repository.

### Steps

**1. Fork the repository**

- Open the original Retail Pricing Engine repository on GitHub.
- Click the **Fork** option.
- Create a fork under your GitHub account.

**2. Clone the fork**

```bash
git clone https://github.com/YOUR-USERNAME/retail-pricing-engine.git
cd retail-pricing-engine
```

**3. Configure upstream remote**

```bash
git remote add upstream https://github.com/ORIGINAL-OWNER/retail-pricing-engine.git
```

**4. Verify remotes**

```bash
git remote -v
```

- `origin` refers to my forked repository.
- `upstream` refers to the original repository.

**5. Synchronize the fork**

```bash
git checkout main
git fetch upstream
git merge upstream/main
git push origin main
```

### Result

The original repository was forked and cloned locally. The upstream remote was configured to keep the fork synchronized with the original repository.

**Repository Link:** [Add your GitHub repository URL]

---

# Task 2: Create a Feature Branch for Festive Discount

### Objective

Create a separate feature branch, implement a festive discount rule, commit changes in small steps, push the branch, and raise a pull request.

### 1. Create a feature branch

```bash
git checkout main
git pull origin main
git checkout -b feature/festive-discount
```

### 2. Implement the festive discount rule

Example pricing logic:

```csharp
public class PricingService
{
    public decimal ApplyFestiveDiscount(decimal price)
    {
        if (price < 0)
        {
            throw new ArgumentException("Price cannot be negative");
        }

        decimal discountRate = 0.10m;

        return price - (price * discountRate);
    }
}
```

This method applies a 10% festive discount to the original price.

### 3. Commit changes in small steps

```bash
git add .
git commit -m "Add festive discount rule"

git add .
git commit -m "Add festive discount validation"
```

### 4. Push the feature branch

```bash
git push -u origin feature/festive-discount
```

### 5. Create a Pull Request

- Open the forked repository on GitHub.
- Click **Compare & pull request**.
- Select the original repository as the base repository.
- Select `main` as the base branch.
- Select `feature/festive-discount` as the compare branch.
- Add a description and create the pull request.

### Result

The festive discount feature was developed in a separate branch and submitted for review through a pull request.

**Pull Request Link:** [Add your pull request URL]

---

# Task 3: Review a Peer Pull Request

### Objective

Review a peer's pull request using a code-review checklist covering correctness, tests, security, and readability.

### Code Review Checklist

| Review Area | What to Check |
|---|---|
| Correctness | Verify that the discount calculation produces the correct price. |
| Tests | Check whether normal and edge cases are tested. |
| Security | Check input validation and ensure sensitive information is not exposed. |
| Readability | Check variable names, formatting, and code structure. |

### Example Review

**1. Correctness**

Check whether the discount is calculated correctly.

Example:

Original price = ₹1,000

Discount = 10%

Final price = ₹900

**2. Tests**

Check whether test cases cover:
- Normal discount calculation.
- Zero price.
- Negative price.
- Invalid discount values.

**3. Security**

- Validate user inputs.
- Avoid exposing passwords or API keys.
- Prevent invalid pricing values.

**4. Readability**

- Use meaningful variable names.
- Avoid unnecessary code duplication.
- Maintain consistent formatting.

### Review Outcome

| Criteria | Outcome |
|---|---|
| Correctness | [Pass / Needs changes] |
| Tests | [Pass / Needs changes] |
| Security | [Pass / Needs changes] |
| Readability | [Pass / Needs changes] |

**Final Decision:** [Approved / Request changes]

### Result

The peer pull request was reviewed using a structured checklist. The review findings were recorded to ensure that the pricing changes meet quality standards.

**Peer Pull Request Link:** [Add the reviewed PR URL]

---

# Task 4: Resolve a Three-File Merge Conflict

### Objective

Resolve a merge conflict introduced when two pull requests modify the same pricing file and related files.

### Why does a merge conflict occur?

A merge conflict occurs when two branches modify the same or overlapping parts of a file and Git cannot automatically determine which changes should be retained.

### Steps to Resolve

**1. Switch to the main branch**

```bash
git checkout main
git pull origin main
```

**2. Create a conflict-resolution branch**

```bash
git checkout -b fix/pricing-merge-conflict
```

**3. Merge the other feature branch**

```bash
git merge feature/another-pricing-rule
```

Git may identify conflicts in three files.

**4. Identify conflicted files**

```bash
git status
```

**5. Open each conflicted file**

Git displays conflict markers:

```text
<<<<<<< HEAD
Current branch changes
=======
Incoming branch changes
>>>>>>> feature/another-pricing-rule
```

- `HEAD` represents the current branch's version.
- The incoming section represents the other branch's version.
- Select or combine the required changes.
- Remove all conflict markers.

**6. Mark conflicts as resolved**

```bash
git add .
```

**7. Commit the resolved changes**

```bash
git commit -m "Resolve pricing merge conflicts"
```

**8. Push the branch**

```bash
git push -u origin fix/pricing-merge-conflict
```

### Result

All three conflicted files were reviewed and resolved manually. The final changes were committed after checking that the pricing logic remained correct.

---

# Task 5: Use Git Stash, Cherry-Pick and Bisect

## A. Git Stash

### Objective

Temporarily save unfinished changes without committing them.

### Commands

```bash
git status
git stash push -m "Save unfinished festive discount work"
```

Switch to another branch:

```bash
git checkout main
```

Return to the feature branch:

```bash
git checkout feature/festive-discount
```

Restore the saved changes:

```bash
git stash pop
```

### Explanation

Git stash temporarily stores uncommitted changes so developers can switch branches without losing their ongoing work.

## B. Git Bisect

### Objective

Identify the commit that introduced a price-calculation bug.

### Commands

Start bisect:

```bash
git bisect start
```

Mark the current buggy commit as bad:

```bash
git bisect bad
```

Mark a previously working commit as good:

```bash
git bisect good GOOD_COMMIT_ID
```

Git checks out commits between the good and bad versions.

Test the pricing calculation at each selected commit.

If the bug is present:

```bash
git bisect bad
```

If the bug is absent:

```bash
git bisect good
```

Continue until Git identifies the first bad commit.

Save the bisect history:

```bash
git bisect log > bisect-log.txt
```

Finish the bisect operation:

```bash
git bisect reset
```

### Explanation

Git bisect uses binary search to identify the commit that introduced a bug. It reduces the number of commits that must be checked manually.

## C. Git Cherry-Pick

### Objective

Apply a specific bug-fix commit to another branch without merging the entire source branch.

### Commands

Switch to the target branch:

```bash
git checkout feature/festive-discount
```

Apply the identified bug-fix commit:

```bash
git cherry-pick FIX_COMMIT_ID
```

If conflicts occur, resolve them and run:

```bash
git add .
git cherry-pick --continue
```

Push the updated branch:

```bash
git push origin feature/festive-discount
```

### Explanation

Git cherry-pick applies the changes introduced by a specific commit to the current branch.

### Result

- Git stash was used to save unfinished work.
- Git bisect was used to identify the faulty commit.
- Git cherry-pick was used to port the bug-fix commit to the required branch.
- The bisect history was saved in `bisect-log.txt`.

**Important:** Bisect identifies the commit that introduced the bug. Cherry-pick should apply the separate commit that fixes it. If the fix does not exist yet, create and commit the fix before cherry-picking it.

---

# Task 6: Compare GitFlow and Trunk-Based Development

### Objective

Compare GitFlow and Trunk-Based Development and recommend a suitable strategy for a retail pricing engine that releases changes weekly.

## GitFlow

GitFlow is a branching strategy that uses multiple branches to manage development and releases.

Common branches:

- `main` – contains production-ready code.
- `develop` – contains ongoing development.
- `feature` – used for new features.
- `release` – used to prepare releases.
- `hotfix` – used to fix urgent production issues.

### Advantages

- Provides a structured release process.
- Supports separate development and release activities.
- Suitable for projects with scheduled release cycles.

### Disadvantages

- More branches to maintain.
- Merging can become complicated.
- Integration may happen less frequently.

## Trunk-Based Development

Trunk-Based Development is a branching strategy where developers frequently integrate small changes into a shared main branch.

### Advantages

- Frequent integration of changes.
- Smaller and easier code reviews.
- Reduced merge conflicts.
- Faster feedback through automated tests.
- Supports continuous delivery.

### Disadvantages

- Requires reliable automated testing.
- Developers must integrate changes frequently.
- Feature flags may be needed to control unfinished features.

## Comparison Table

| Feature | GitFlow | Trunk-Based Development |
|---|---|---|
| Branching | Multiple long-lived branches | Mainly one main branch |
| Feature development | Feature branches | Short-lived branches |
| Integration | Less frequent | Frequent |
| Merge conflicts | Can be higher | Generally lower |
| Release process | Separate release branches | Frequent releases from main |
| Complexity | More complex | Simpler |
| Best suited for | Scheduled releases | Continuous delivery |

## Recommended Strategy: Trunk-Based Development

Trunk-Based Development is recommended for the Retail Pricing Engine.

### Reasons

1. The team releases pricing changes every week.
2. Developers can integrate changes frequently.
3. Small changes are easier to review and test.
4. Frequent integration reduces the risk of large merge conflicts.
5. Automated tests help maintain the stability of the main branch.
6. Feature flags can keep unfinished pricing rules disabled until they are ready.

### Conclusion

Trunk-Based Development is a better fit because it supports frequent integration, faster feedback, and continuous delivery. With automated testing and short-lived feature branches, the team can keep the main branch stable and deployable.

---

# Final Deliverables

| Deliverable | Evidence |
|---|---|
| Repository link | GitHub fork URL |
| Pull request evidence | Festive discount PR URL |
| Peer review | Review checklist and decision |
| Merge conflict resolution | Conflict-resolution commit |
| Git stash | Stash commands and demonstration |
| Git bisect | `bisect-log.txt` |
| Git cherry-pick | Bug-fix cherry-pick commit |
| Strategy recommendation | GitFlow vs Trunk-Based comparison in this README |

---

# Overall Conclusion

This task demonstrates how Git and GitHub support collaborative software development.

Forking and cloning help developers work independently while staying connected to the original repository. Feature branches and pull requests support controlled code changes and reviews. Merge conflict resolution helps combine changes from multiple developers safely.

Git stash, bisect, and cherry-pick help manage unfinished work, identify bugs, and transfer fixes between branches.

For a retail pricing engine with weekly releases, Trunk-Based Development combined with automated testing is recommended to keep the main branch stable and deployable.