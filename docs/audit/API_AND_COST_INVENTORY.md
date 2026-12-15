# API and Cost Inventory

## Summary

**LibraManagement** uses **zero paid APIs, zero external SaaS subscriptions, and zero usage-based third-party APIs**.

## Infrastructure & Service Inventory

| Service / Component | Purpose | Plan / Tier | Credit Card / Auto-Billing | Free-Tier Limits & Restrictions | Commercial-Use Eligibility | Alternative |
|---|---|---|---|---|---|---|
| **Vercel (Hosting & Container Runtime)** | Hosts `Dockerfile.vercel` container (`libramanagement.vercel.app`) | **Hobby** (Free) | Not required for Hobby; no auto-overage billing (features pause/rate-limit at threshold) | 100 GB Fast Data Transfer, 1M Function Invocations, 10 GB Fast Origin Transfer, 4 hrs Active CPU, 360 GB-hrs memory/month; 1 concurrent build; 10 VCR repos | **Personal / Non-Commercial ONLY** under Vercel Terms Section 4 | Upgrade to **Vercel Pro** ($20/seat/mo) or self-host Docker container on owned VPS/cloud if used commercially |
| **GitHub** | Source repository (`VasuRachhadiya/LibraManagement`) & Git push deploy trigger | GitHub Free | None required | Public repo unlimited; GitHub Actions not used in this repo | Permitted | GitLab / Gitea / self-hosted Git |
| **SQLite (Embedded DB)** | Relational data store (`library.db` / `/tmp/library.db`) | Embedded open-source library (`Apache-2.0` wrapper) | None | Single-file local/container DB; ephemeral on Vercel container cold starts | Permitted | Managed PostgreSQL (e.g., Neon/Supabase) if persistent multi-instance production DB is needed |
| **AI / Maps / Email / SMS / Payment APIs** | None integrated | N/A | N/A | N/A | N/A | N/A |

## Cost Risk Assessment

- **Hidden recurring costs**: **None** in application code.
- **Unexpected usage-based billing**: **None** on Hobby plan (Vercel Hobby caps/pauses rather than auto-charging overages), though commercial use violates Hobby Terms of Service.
