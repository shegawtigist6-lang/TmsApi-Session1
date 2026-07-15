# TMS API Versioning Policy

This document defines how the Training Management System (TMS) API manages changes, deprecates old versions, and communicates updates to client integrations.

## 1. Breaking vs. Non-Breaking Changes

### Breaking Changes (Requires a Major Version Bump)
Any change that forces clients to modify their existing codebase to prevent service interruption:
* Removing or renaming resource fields, properties, or URL parameters.
* Changing HTTP response status codes.
* Tightening validation rules (e.g., making an optional field required).
* Changing default sorting behaviors or default filtering logic.

### Non-Breaking Changes (Additive)
Changes that can be deployed safely without affecting existing integrations:
* Adding new API endpoints or resources.
* Adding new optional fields to existing response payloads.
* Adding new optional query parameters.

---

## 2. Sunset and Deprecation Window

* **Minimum Support**: Once a new major version (e.g., V2) is released, the legacy version (e.g., V1) is officially deprecated and remains active for a minimum of **6 months**.
* **Rationale**: This window ensures that rural training centers operating on quarterly IT maintenance cycles have sufficient time to plan, test, and execute migrations safely.

---

## 3. Version Migration and Skipping

* **Direct Upgrades**: Clients are allowed to skip intermediate versions (e.g., migrating directly from V1 to V3). 
* **No Forced Paths**: Integrations are not forced to deploy or run intermediate releases during their upgrade cycle.

---

## 4. Communication Strategy

From the launch date of a new API version, the deprecation process for the older version includes:
1. **HTTP Headers**: Returning `Deprecation: true`, `Sunset`, and `Link` headers on every legacy response.
2. **Changelog**: Publishing clear release notes detailing what has changed.
3. **Proactive Alerts**: Sending email notifications to all teams holding active API keys.
4. **Shutdown Invite**: Sending a calendar invitation marking the definitive legacy version shutdown date.
---

## 5. Alternative Versioning (Header-based Escape Hatch)
For specific partner integrations (such as mobile clients utilizing CDN caching) where URL-segment versioning is not feasible, the API supports header-based versioning as an opt-in alternative:
* **Header Name**: `X-Api-Version`
* **Usage**: `GET /api/courses` with header `X-Api-Version: 2.0` resolves to the V2 controller.
* **Note**: URL-segment versioning remains the primary and default method, as it provides greater visibility during system monitoring and incident response.