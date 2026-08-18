# 📜 Project Development & Git Commit Rules

## 1. Git Commit Standards
- **Phased & Modular Commits**: Commit after completing each self-contained task or phase.
- **Direct Action Phrasing**: Use clear, imperative verbs (`Add`, `Update`, `Fix`, `Setup`, `Implement`, `Refactor`).
- **No Synthetic Prefixes**: Do NOT use `feat(phase-N):` prefixes.

### Example Commit Messages:
- `Setup core architecture, authentication, and scalar openapi`
- `Add properties, units, and tenant management modules`
- `Implement lease lifecycle, 1-click renewal engine, and rent roll ledger`
- `Fix overlapping active lease date validation for units`
- `Add 1-click renewal modal with rent escalation presets`

## 2. Branching Model
- `master`: Production-ready, stable milestone branch.
- `dev`: Active development working branch.
- Always work and commit on the `dev` branch during active feature implementation.

## 3. Session & Tracking
- Daily session logs reside in `agent/sessions/DD-MM-YYYY.md` (gitignored).
- The roadmap file `agent/ROADMAP.md` is strictly tracked in version control.
