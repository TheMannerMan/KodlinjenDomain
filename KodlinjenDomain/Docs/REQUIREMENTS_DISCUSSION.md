# Anti-Grooming Platform:  Discussion Points & Open Questions

## Document Overview
This document contains critical questions and discussion points that need to be addressed during the development of the anti-grooming verification platform. The platform aims to prevent child grooming by enabling identity verification through BankID/Passport and linking social media accounts to verified identities.

**Document Version:** 1.0  
**Last Updated:** 2025-12-16  
**Status:** Draft - Requires Team Discussion

---

## 1. Security & Privacy

### **1.1 BankID Integration**
- **Question:** How is BankID verification handled technically?  Direct integration or via third-party service?
- **Question:** How is VerificationIdentifierHash hashed and stored?  Which hash algorithm? 
- **Question:** How do you prevent the same BankID from creating multiple accounts via different devices/browsers? 
- **Important:** GDPR compliance when storing verification data

### **1.2 Passport Verification**
- **Question:** How is passport verification implemented practically? (LinkedIn uses manual review)
- **Question:** Who reviews passports?  Internal administrators or external service? 
- **Question:** How long does passport review take and how is "pending status" handled?

### **1.3 Child Data Protection (GDPR)**
- **Question:** What legal requirements exist for storing data about children under 13/15/18 years? 
- **Question:** Is explicit parental consent required when registering a child account?
- **Question:** How is "right to be forgotten" handled for children? 
- **Question:** What data can be stored for how long for children vs adults?

### **1.4 Evidence for Police Reports**
- **Question:** What data needs to be preserved to be useful in police investigations?
- **Question:** How long must data be stored to be legally valid?
- **Question:** Is special encryption or secure storage required for evidence? 
- **Question:** What documentation is required for police reports (timestamps, IP addresses, metadata)?

---

## 2. Usernames & Verification

### **2.1 Duplicate Usernames**
- **Problem:** Two people want to register the same username on the same platform (e.g., "john_doe" on Snapchat)
- **Question:** First-come-first-served, or do you require proof of ownership?
- **Suggestion:** Implement ownership verification (e.g., post a code on the profile)
- **Question:** What happens if someone incorrectly registers someone else's username?  Dispute process?

### **2.2 Username Changes**
- **Question:** What happens if a user changes their username on social media?
- **Question:** Can users update their social media accounts in the system?
- **Question:** Is history of old usernames retained (for traceability)?

### **2.3 Multiple Accounts on Same Platform**
- **Confirmed:** A person can have multiple accounts on the same platform (personal + professional Facebook)
- **Question:** Is there a maximum limit for accounts per platform per user?
- **Question:** How is it communicated which account is primary vs secondary?

### **2.4 Unsupported Platforms**
- **Question:** What happens if someone wants to register an account from a platform you don't support yet?
- **Question:** Can users suggest new platforms? 
- **Question:** How quickly can new platforms be added? 

---

## 3. Verification Links

### **3.1 Expiration**
- **Confirmed:** Links should have expiration dates
- **Question:** How long should a link be valid? (24h, 7 days, 30 days?)
- **Question:** Can the creator choose expiration date, or is it fixed? 
- **Question:** What happens if someone clicks an expired link?  Can the creator renew it?

### **3.2 Rate Limiting (Abuse Prevention)**
- **Problem:** Prevent users from creating thousands of links via scripts
- **Question:** Maximum number of links per user per day/week? 
- **Question:** Different limits for children vs adults?
- **Question:** What happens if someone reaches the limit?  Temporary block?  Notification to admin?

### **3.3 Link History**
- **Question:** Can users see a list of all links they've created? 
- **Question:** Can users delete/revoke a link after it's been sent?
- **Question:** Are links that were never used (Pending) displayed differently than verified links?

### **3.4 Creating Links for Already Verified Accounts**
- **Confirmed:** If a username is already verified, no link is needed
- **Question:** Can someone still create a link "just to be sure"?
- **Question:** Or is link creation completely blocked for already verified accounts?

---

## 4. Flags & Automatic Detection

### **4.1 Thresholds for Automatic Flags**
- **Question:** After how many links should an unverified account be flagged?  (Suggestion: 10)
- **Question:** After how many reports should a verified account be flagged? (Suggestion: 3)
- **Question:** After how many child accounts should a parent be flagged? (Suggestion:  8-10)
- **Question:** After how many links per week should a verified user be flagged? (Suggestion:  50)
- **Important:** These values need to be balanced to avoid false positives

### **4.2 Detection Time Frames**
- **Question:** Are links counted within 30 days, 90 days, or total ever?
- **Question:** Should old flags automatically be removed after a certain time?
- **Question:** Should the system count links/reports per time period or cumulatively?

### **4.3 Flag Visibility**
- **Question:** Which flags should be public vs admin-only?
  - `ExcessiveLinksWithoutVerification` → **Public? ** (warns children)
  - `ExcessiveLinkCreation` → **Admin-only?** (requires review first)
  - `ExcessiveChildAccounts` → **Admin-only** (sensitive)
  - `MultipleReports` → **Public?** (important warning)
  - `PoliceInvestigation` → **Public** (serious warning)
  - `ConfirmedGroomer` → **Public** (critical warning)

### **4.4 Flag Removal/Resolution**
- **Question:** Can users dispute a flag? 
- **Question:** Who can remove flags? Only SuperAdmin or also Moderators?
- **Question:** What happens to flags after police investigation?  Are they removed or remain? 

---

## 5. Reports

### **5.1 Report Types**
- **Suggestion:** Grooming, Harassment, SuspiciousBehavior, Impersonation, InappropriateContent, Other
- **Question:** Are these categories sufficient?  Is anything missing?
- **Question:** Should certain types automatically be escalated to higher priority?

### **5.2 Evidence and Documentation**
- **Question:** What format should evidence have? (URLs, file uploads, text?)
- **Question:** Maximum size for uploaded files (screenshots, chat logs)?
- **Question:** How is sensitive material stored (screenshots with child content)?
- **Important:** GDPR and child pornography legislation - how is illegal material handled?

### **5.3 Reporting Process**
- **Question:** Can the same user report the same account multiple times?
- **Question:** What prevents "revenge reporting" (false reports to harm someone)?
- **Question:** Should the reporter be anonymous to the reported party? 
- **Question:** Can the reported see who reported them?  (May scare children from reporting)

### **5.4 Automatic Escalation**
- **Question:** When should a report automatically be escalated to police?
- **Question:** What role do administrators have in assessing whether a police report should be made?
- **Question:** Are you legally obligated to report certain types of reports?

---

## 6. Age Transition (Child → Adult)

### **6.1 Transition Process When Child Turns 18**
- **Confirmed:** Children need to verify themselves with BankID when they turn 18
- **Question:** How long is "reasonable time" to verify?  (30 days, 60 days, 90 days?)
- **Question:** What happens if they don't verify within the time limit?  Account suspended?  Deleted?
- **Question:** Do they keep their registered social media accounts during transition?

### **6.2 Age Transition Notifications**
- **Question:** When should notification be sent?  On 18th birthday? 30 days before?
- **Question:** Should both child and parents be notified?
- **Question:** What happens to the parent-child relationship?  Automatically deleted or kept in history?

### **6.3 Question About "Teen Independence"**
- **Future Feature:** Parent can "pause" verification for teenager (16-17 years)
- **Question:** What risks does this entail? Can it be abused?
- **Question:** Should the child be able to "reactivate" verification without parental consent?

---

## 7. Administrators & Moderation

### **7.1 Administrator Roles**
- **Suggestion:** SuperAdmin, Moderator, Reviewer, Support
- **Question:** What permissions does each role have exactly?
- **Question:** Can Moderators suspend accounts directly or is SuperAdmin required?
- **Question:** Can Reviewers create flags or only view them?

### **7.2 Report Review Workflow**
- **Question:** How are reports distributed among administrators?  (Queue system, manual assignment, AI?)
- **Question:** Is there an SLA (Service Level Agreement) for how quickly reports must be reviewed?
- **Question:** What happens if an administrator cannot make a decision? Escalation process?

### **7.3 Administrator Security**
- **Question:** How are administrators verified?  Same BankID system?
- **Question:** How are administrator actions logged?  (AuditLog covers this, but who monitors?)
- **Question:** Is two-factor authentication (2FA) needed for administrators?

---

## 8. Notifications

### **8.1 Notification Channels**
- **Question:** How are notifications delivered? (In-app, email, SMS, push notifications?)
- **Question:** Can users choose which notifications they want to receive?
- **Question:** How are notifications handled for children?  Through parents as well?

### **8.2 Critical Notifications**
- **Question:** Which notifications must users receive even if they've disabled notifications?
  - AccountFlagged? 
  - VerificationRequired (at age 18)?
  - PoliceInvestigation? 

---

## 9. Scalability & Performance

### **9.1 Search**
- **Question:** How fast must search be? (Real-time, <1 second, <5 seconds?)
- **Question:** Do you support fuzzy search (typos)? E.g., "john_deo" finds "john_doe"?
- **Question:** What indexes are needed in the database for optimal search? 

### **9.2 Scaling with Growth**
- **Question:** How many users do you expect in the first year? After 5 years?
- **Question:** How many verification links are created per day (estimate)?
- **Question:** Does the system need to scale internationally or just Sweden/Nordics?

---

## 10. Business Model & Legal

### **10.1 Funding**
- **Question:** Is the service free or payment model (freemium, subscription)?
- **Question:** If payment model, is a Payment entity needed?
- **Question:** Who finances operations and administration?

### **10.2 Legal Liability**
- **Question:** What legal liability do you have if grooming occurs despite verified account?
- **Question:** Do users need to accept terms of service that disclaim liability?
- **Question:** What rules apply for data storage according to Swedish/EU law?

### **10.3 Cooperation with Authorities**
- **Question:** Do you have contact with police/BRIS/Save the Children?
- **Question:** Do you need to register the service with any authority (Data Inspectorate)?
- **Question:** How are criminal reports handled practically?

---

## 11. User Interface & UX

### **11.1 Search Function**
- **Question:** What do search results look like? What is displayed?
  - Verification status (checkmark)?
  - Flags (warning triangle)?
  - Platform icon?
  - Verification date?
- **Question:** Can search results be filtered (e.g., only flagged accounts)?

### **11.2 Child-Friendly Interface**
- **Question:** How do you make the interface child-friendly/easy to understand?
- **Question:** Is different UI needed for children vs adults?
- **Question:** What languages should be supported?  (Swedish, English, others?)

### **11.3 Mobile vs Desktop**
- **Question:** Is this primarily a mobile app or web application?
- **Question:** Are native apps (iOS/Android) needed or is progressive web app (PWA) sufficient?

---

## 12. Technical Questions

### **12.1 Database & Architecture**
- **Question:** SQL or NoSQL database? (Probably SQL for relational data)
- **Question:** Cloud platform (Azure, AWS, Google Cloud) or on-premise?
- **Question:** Backup strategy and disaster recovery? 

### **12.2 API & Integrations**
- **Question:** Do external parties need to integrate with you (API for partners)?
- **Question:** Open API for third-party developers or only internal? 

### **12.3 Testing & Quality Assurance**
- **Question:** How are automatic flags tested? (Risk of false positives is high)
- **Question:** Is beta testing with real families needed before launch?
- **Question:** Penetration testing for security?

---

## 13. Future Features (to keep in mind)

### **13.1 Features Discussed but Not Decided**
- Teenager can "pause" verification (16-17 years)
- Multiple parents per child (shared custody) - partially solved
- User blocking
- Reporting/statistics for parents (how many links does my child create?)
- AI-based detection of grooming patterns

### **13.2 Potential Extensions**
- Integration with school IT systems? 
- Toolbox for parents (educational material about grooming)?
- Warning system on first contact from unverified person?
- Collaboration with social media platforms for direct integration?

---

## 14. MVP Prioritization (Minimum Viable Product)

### **Question:** What MUST be in the first version?
**Suggested MVP Features:**
1. ✅ Account creation with BankID
2. ✅ Registration of social media accounts
3. ✅ Parent can create child account
4. ✅ Search function (verify username)
5. ✅ Create and send verification links
6. ✅ Automatic flagging (at least 1-2 types)
7. ✅ Basic reporting system
8. ✅ Admin interface for review

**Suggested for Later Versions:**
- Advanced reporting
- Multiple verification methods (passport)
- AI-based detection
- Mobile apps
- Internationalization

---

## Summary:  Critical Decisions Needed

### **Highest Priority:**
1. **GDPR & Legal:** How is data about children handled legally? 
2. **BankID Integration:** Technical implementation and cost? 
3. **Flag Thresholds:** What numbers are used for automatic detection?
4. **Evidence Handling:** How is material for police reports stored securely?
5. **Duplicate Usernames:** How are conflicts handled?

### **Medium Priority:**
6. Notification channels and frequency
7. Administrator roles and permissions
8. Rate limiting for links
9. Link expiration time
10. Visibility of different flag types

### **Lower Priority:**
11. UI/UX design
12. Mobile vs desktop
13. Future features
14. Internationalization
15. Third-party API

---

## Document Maintenance

**Review Frequency:** This document should be reviewed and updated: 
- Before each major sprint planning session
- When new legal/compliance requirements are identified
- After significant architectural decisions
- Quarterly as minimum

**Responsibility:** Product Owner and Technical Lead should jointly maintain this document.

---

**This is an important and meaningful application.  Good luck with the project!** 🎯