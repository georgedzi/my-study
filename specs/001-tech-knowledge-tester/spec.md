# Feature Specification: Tech Knowledge Tester

**Feature Branch**: `001-tech-knowledge-tester`

**Created**: 2026-12-16

**Status**: Draft

**Input**: User description: "I want to develop a local browser app that can test someone on knowledge on a particular tech. So no need for things like authentication. Tech like (let's call these topics) Angular, Java, Custom, etc. It should test the user in various ways, such as multiple choice, fill in the correct code, and at LEAST 5 other types of questions. The user should have two types of interfaces: an interface to upload questions (plain text, docs, URLs to scrape questions from, screenshots), and an interface to begin the test based off the topic uploaded. This should have the ability to plug into a model to create new tests, or re-use a previously generated test. When creating the test it should ask what type of questions are desired and how many. It should have a backend that the frontend can retrieve from. The backend will store the tests so they can be later re-used. The questions are to be stored in a SQL database using SQLite. The backend can be coded in .NET. The front end can be Angular."

## Clarifications

### Session 2026-12-19

- Q: What happens to saved tests when a question they use is edited or deleted? → A: Each saved test keeps its own copy of its questions; bank edits and deletions affect only tests created afterwards.
- Q: Which AI model does the app connect to? → A: Claude, working from Claude Code rather than embedded in the app. The app records requests; Claude reads them along with the existing questions and their structure, and writes the results back.
- Q: Do screenshot and web page imports work without Claude? → A: Screenshots need Claude. Web pages work without it only when questions are clearly written out on the page.
- Q: How does partial credit count? → A: Each question is worth 1 point. Matching and multi-blank fill-in-the-code questions earn fractions; all other types are all-or-nothing.
- Q: What if the machine has none of the required tools installed? → A: The project includes a prerequisite check that works on a fresh machine. It reports what is missing or too old and either installs it with the user's consent or explains how to.

### Session 2026-12-22

- Q: Which database stores the questions and tests? → A: SQL Server Express LocalDB, replacing SQLite named in the original description, so the data can be browsed in SQL Server Management Studio. The prerequisite check requires LocalDB and lists SSMS as optional.

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Take a test on a topic from saved questions (Priority: P1)

A learner opens the app, picks a topic (for example "Angular"), chooses which question types they want and how many questions, and takes the test. Each question is shown one at a time in a format suited to its type. At the end the learner sees a score, which answers were right or wrong, the correct answers, and explanations.

**Why this priority**: Taking a test is the core value of the app. With a small set of questions in the bank (even entered by hand), this story alone delivers a working study tool.

**Independent Test**: Seed one topic with at least one question of each supported type, start a test, answer every question, and confirm the results screen shows a correct score and per-question feedback.

**Acceptance Scenarios**:

1. **Given** the topic "Java" has 30 saved questions across several types, **When** the learner selects "Java", picks "Multiple choice: 5, Predict the output: 3", and starts, **Then** a test of exactly 8 questions in those types is presented.
2. **Given** a test is in progress, **When** the learner answers a question and moves on, **Then** their answer is kept and they can go back to review or change it before submitting.
3. **Given** the learner submits a finished test, **When** results are shown, **Then** each question shows the learner's answer, the correct answer, whether it was correct, and an explanation where one exists, plus an overall score as points and a percentage.
4. **Given** the learner asks for more questions of a type than the bank holds for that topic, **When** they try to start, **Then** they are told how many are available and can lower the count or request the shortfall from Claude.

---

### User Story 2 - Add questions to a topic from different sources (Priority: P2)

A learner or teacher builds up a topic's question bank by importing material. They can paste plain text, upload a document, give one or more web page addresses, or upload screenshots. The app pulls questions out of that material (or, when the material is study content rather than questions, proposes questions from it), shows them for review, and lets the user edit, discard, or accept each one before it is saved to the topic.

**Why this priority**: Without an easy way to fill the bank, the app is only as useful as what is entered by hand. This is the second half of the two interfaces the user asked for.

**Independent Test**: Import a plain-text file containing 10 written questions into a new topic "Custom: Kubernetes", accept them in the review step, and confirm they appear in the topic's question bank and can be used in a test.

**Acceptance Scenarios**:

1. **Given** the user is on the upload screen, **When** they create a new topic called "Kubernetes", **Then** it appears in the topic list alongside existing topics such as "Angular" and "Java".
2. **Given** the user pastes text that contains numbered questions with answers, **When** they submit it, **Then** the app shows each detected question with its type, answer options, and correct answer for review.
3. **Given** the user uploads a document, **When** processing finishes, **Then** detected questions are listed for review the same way as pasted text.
4. **Given** the user enters a web page address, **When** the app retrieves the page, **Then** questions clearly written out on it are listed for review (or, if there are none, the user can ask Claude to propose some from its content), and the source address is recorded against each question.
5. **Given** the user uploads a screenshot of a quiz, **When** Claude has fulfilled the resulting request, **Then** the questions read from the image are listed for review.
6. **Given** a list of proposed questions, **When** the user edits one, discards another, and accepts the rest, **Then** only the accepted (and edited) questions are saved to the topic.
7. **Given** a source cannot be read (unreachable address, unsupported file, unreadable image), **When** the user submits it, **Then** a clear message says what failed and nothing is saved.

---

### User Story 3 - Have Claude generate a new test (Priority: P2)

When starting a test, the learner chooses "Generate new test" and picks the topic, the question types, and how many of each. The app saves this as a request. The learner then asks Claude, in Claude Code, to fulfil it. Claude reads the request, the topic's existing questions, and the structure each question type needs, then writes new questions back. The app checks them and saves the finished test, ready to take now or later.

**Why this priority**: This is what keeps the app useful after the learner has seen every question in the bank, and it was named explicitly in the request. It depends on Claude Code being available, so the app must still work without it.

**Independent Test**: Request a 10-question test on "Angular" using four question types, have Claude fulfil it from Claude Code, take the test, and confirm it appears in the list of saved tests afterwards.

**Acceptance Scenarios**:

1. **Given** the learner requests 4 "Spot the bug" and 6 "Multiple choice" questions on "Angular", **When** Claude fulfils the request, **Then** a 10-question test with exactly those types and counts is ready to take.
2. **Given** a request has been saved, **When** the learner views it, **Then** they see its status, what to do in Claude Code to fulfil it, and an option to cancel it.
3. **Given** Claude submits a question that is malformed (for example, no correct answer marked), **When** the app checks it, **Then** it is rejected with a reason Claude can act on, and the learner is never shown a question that cannot be graded.
4. **Given** a request is still waiting, **When** the learner uses the rest of the app, **Then** everything that does not need Claude works normally.
5. **Given** a generated test, **When** it is saved, **Then** its questions are also added to the topic's question bank, marked as AI-generated.
6. **Given** the topic already has questions, **When** Claude generates more, **Then** the new questions do not repeat existing ones.

---

### User Story 4 - Reuse a previously created test (Priority: P3)

The learner opens a list of saved tests for a topic, sees when each was created, its question types and count, and past scores, and retakes one exactly as it was.

**Why this priority**: Retaking the same test measures improvement and avoids repeated generation. It relies on tests already being saved by Stories 1 and 3.

**Independent Test**: Take a test, return to the start screen, choose it from the saved-tests list, retake it, and confirm the same questions appear and both attempts are listed with their scores.

**Acceptance Scenarios**:

1. **Given** three saved tests exist for "Java", **When** the learner opens the saved-tests list for "Java", **Then** each shows its name, creation date, question count, question types, and best and most recent score.
2. **Given** the learner selects a saved test, **When** they start it, **Then** the same questions are presented (the order of questions and of answer options may be shuffled if the learner chooses).
3. **Given** the learner no longer wants a saved test, **When** they delete it, **Then** it is removed from the list after confirmation, and its questions remain in the topic's bank.

---

### User Story 5 - Manage topics and the question bank (Priority: P3)

The user browses a topic's questions, filters them by type or source, edits or deletes individual questions, adds a question by hand, and renames or deletes topics.

**Why this priority**: Keeps the bank accurate over time, but the app is usable without it.

**Independent Test**: Open "Angular", filter to "True/False", edit one question's explanation, delete another, and confirm the changes appear in the next test.

**Acceptance Scenarios**:

1. **Given** a topic with questions, **When** the user filters by type, **Then** only questions of that type are listed, with a count.
2. **Given** the user adds a question by hand, **When** they choose its type, **Then** the form shows the fields that type needs (for example, options and correct choice for multiple choice; code with blanks and expected answers for fill-in-the-code).
3. **Given** the user deletes a topic, **When** they confirm, **Then** the topic, its questions, and its saved tests are removed.

---

### Edge Cases

- A topic has no questions: building a test from the bank is blocked with a prompt to upload questions or request some from Claude.
- The same question is imported twice (from the same or another source): the review step flags likely duplicates of questions already in the topic.
- A document or page is very large: the app processes it within a stated size limit and tells the user if content beyond the limit was skipped.
- An external web page being imported blocks automated access or needs a login: the user is told the page could not be read and is offered pasting the text instead.
- A screenshot is blurry or contains no questions: the user is told nothing usable was found.
- Claude produces fewer questions than asked: the request shows how many were accepted, and the learner can take the shorter test, leave the request open, or cancel it.
- A request is never fulfilled: it stays in the waiting list until it is fulfilled or cancelled, and blocks nothing else.
- A topic is deleted while it has waiting requests: those requests are deleted with it.
- A question is edited or deleted after being used in a saved test: the saved test is unchanged (see FR-032).
- The project is set up on a machine with none of the required tools: the prerequisite check still runs and lists everything that is needed.
- A required tool is installed but too old, and other projects may rely on it: the user is warned before anything is replaced.
- A tool cannot be installed automatically (no installer available, no administrator rights, or no internet connection): the user is given manual steps and the official download address.
- The learner closes the browser mid-test: the in-progress attempt is kept and can be resumed or abandoned.
- Free-text answers (short answer, fix the code) cannot be graded with certainty: see FR-021.
- Code in questions and answers keeps its formatting (indentation, line breaks) everywhere it is shown.
- Two topics share a name with different case ("java" vs "Java"): topic names are unique regardless of case.

## Requirements *(mandatory)*

### Functional Requirements

**Topics**

- **FR-001**: Users MUST be able to create, rename, and delete topics. The app MUST ship with starter topics "Angular" and "Java" (empty or lightly seeded), and any other name the user types is accepted as a custom topic.
- **FR-002**: Topic names MUST be unique, ignoring letter case.

**Question types**

- **FR-003**: The system MUST support these question types, each with its own presentation and grading rule:
  1. **Multiple choice**: one correct option out of several. Graded by exact match.
  2. **Fill in the code**: a code snippet with one or more blanks; the learner types the missing code. Scored per blank against one or more accepted answers, ignoring surrounding whitespace.
  3. **Multiple select**: "choose all that apply". Correct only when exactly the right set is chosen; the results screen also shows partial matches.
  4. **True / False**: a statement to judge. Graded by exact match.
  5. **Predict the output**: a code snippet; the learner states what it prints or returns. Graded against the expected output, ignoring trailing whitespace.
  6. **Spot the bug**: a numbered code snippet; the learner selects the line(s) containing the defect. Graded against the marked line(s).
  7. **Order the code**: shuffled lines or steps the learner arranges into the correct order. Graded on exact order; results show which positions were wrong.
  8. **Matching**: two lists (for example, terms and definitions) the learner pairs up. Scored per correct pair.
  9. **Short answer**: a free-text explanation of a concept. Graded per FR-021.
  10. **Fix the code**: a broken snippet the learner rewrites so it works. Graded per FR-021.
- **FR-004**: Every question MUST store its type, prompt, the data its type needs, the correct answer(s), an optional explanation, an optional difficulty (easy / medium / hard), its source, and the topic it belongs to.

**Uploading questions**

- **FR-005**: Users MUST be able to add questions to a topic from: pasted plain text, an uploaded document (at least plain text, Markdown, Word, and PDF), one or more web page addresses, and one or more images (screenshots).
- **FR-006**: The system MUST extract questions written out in the source material. When the source is study material without clearly written questions, the system MUST offer to create a Claude request to propose questions from it.
- **FR-007**: Uploaded images MUST be saved as a Claude request so that Claude can read them and submit the questions they contain.
- **FR-008**: All questions extracted or proposed from uploaded material MUST go through a review step where the user can edit, change the type of, discard, or accept each one (and accept all) before anything is saved.
- **FR-009**: The review step MUST flag questions that look like duplicates of ones already in the topic.
- **FR-010**: Each saved question MUST record where it came from (pasted text, file name, web address, image name, AI-generated, or manual entry).
- **FR-011**: When a source cannot be read, the system MUST show which source failed and why, and MUST NOT save partial results from it without the user's review.

**Creating and taking tests**

- **FR-012**: When starting a test, the user MUST be able to choose a topic and then one of: (a) build a test from the topic's question bank, (b) request a new test from Claude, or (c) reuse a saved test.
- **FR-013**: For options (a) and (b), the system MUST ask which question types are wanted and how many of each, and MUST show how many bank questions are available per type for the topic. Optional filters: difficulty, and a choice to prefer questions not seen recently.
- **FR-014**: When building from the bank, the system MUST select questions at random within the chosen types and counts.
- **FR-015**: A request for a new test MUST record the topic, the chosen types, and the count of each. The system MUST check that every question Claude submits is complete and gradable for its type, and MUST reject any that are not, stating why.
- **FR-016**: Every created test (from the bank or generated) MUST be saved with a name (defaulted from topic and date, editable), its topic, and its ordered list of questions, so it can be reused.
- **FR-032**: A saved test MUST keep its own copy of its questions as they were when the test was created. Editing or deleting a question in the bank MUST NOT change existing saved tests or past attempts.
- **FR-017**: Questions produced by Claude for a test MUST be added to the topic's bank and marked as AI-generated.
- **FR-018**: During a test, the learner MUST be able to move forward and back, change answers, skip a question, and see progress (for example "7 of 20"). Submitting with unanswered questions MUST ask for confirmation.
- **FR-019**: The learner MUST be able to shuffle question order and answer-option order when starting a test.
- **FR-020**: An in-progress attempt MUST be kept if the browser is closed, and the learner MUST be able to resume or abandon it.

**Grading and results**

- **FR-021**: For short-answer and fix-the-code questions, the learner MUST be shown the model answer and mark themselves correct or incorrect. They MUST also be able to request grading by Claude, which records a correct/incorrect result with a short reason.
- **FR-022**: After submission, the system MUST show the overall score (points and percentage), a per-type breakdown, and for each question the learner's answer, the correct answer, correct / partly correct / incorrect status, and the explanation.
- **FR-023**: Every attempt MUST be stored with its date, time taken, answers, and score, and listed under the test it belongs to.
- **FR-033**: Each question MUST be worth 1 point. Matching questions earn the fraction of pairs matched correctly, and fill-in-the-code questions earn the fraction of blanks filled correctly. All other types earn 1 or 0.
- **FR-034**: The learner MUST be able to override a grade given by themselves or Claude on short-answer and fix-the-code questions, and the attempt's score MUST update to match.

**Saved tests and question bank management**

- **FR-024**: Users MUST be able to list saved tests per topic, showing name, creation date, question count, question types, number of attempts, and best and latest score.
- **FR-025**: Users MUST be able to retake, rename, and delete saved tests. Deleting a test MUST NOT delete its questions from the bank.
- **FR-026**: Users MUST be able to browse, filter (by type, difficulty, source), add, edit, and delete questions in a topic's bank.
- **FR-027**: Deleting a topic MUST delete its questions, saved tests, and attempts after the user confirms.

**Working with Claude and app setup**

- **FR-028**: The system MUST keep a list of Claude requests (generate a test, propose questions from material, read screenshots, grade answers), each with a status of waiting, completed, or cancelled, and MUST show the user how to have them fulfilled in Claude Code.
- **FR-035**: Claude, working from Claude Code on the same machine, MUST be able to read waiting requests with their material, read a topic's existing questions, read the structure required for each question type, and submit results against a request.
- **FR-036**: Results submitted by Claude MUST pass the same checks as any other question before being stored. Claude MUST NOT need to alter stored data in any other way.
- **FR-037**: The app MUST NOT require an AI account key or call an AI service itself.
- **FR-029**: All features that do not need Claude (manual entry; extraction of clearly written questions from text, documents, and web pages; building tests from the bank; reusing tests; grading, including self-marking) MUST work when Claude Code is not running or not installed.
- **FR-030**: The app MUST run locally on the user's machine, be used through a web browser, and require no sign-in.
- **FR-031**: All topics, questions, tests, and attempts MUST be stored persistently on the user's machine and survive restarts of the app.

**Setup on a fresh machine**

- **FR-038**: The project MUST include a prerequisite check that runs on a fresh machine using only what the operating system already provides.
- **FR-039**: The check MUST cover every tool needed to build and run the app, and MUST report each one as OK, missing, or too old, showing the version found and the minimum version required. Optional tools, such as Claude Code, MUST be reported separately and MUST NOT cause the check to fail.
- **FR-040**: For each missing or outdated tool, the check MUST offer to install it, and MUST also give manual steps with the official download address. It MUST NOT install, replace, or remove anything without the user's consent, and MUST warn before replacing an existing version.
- **FR-041**: The check MUST be safe to run repeatedly, and MUST confirm when the machine is ready.
- **FR-042**: The setup documentation MUST start with the prerequisite check, list every required tool with its minimum version, and take a user from a fresh machine to a running app without assuming anything is already installed.

### Key Entities

- **Topic**: A subject area to be tested on (e.g., Angular, Java, or any custom name). Has a unique name and optional description. Owns questions and tests.
- **Question**: A single item in a topic's bank. Has a type (one of the ten in FR-003), prompt, type-specific content (options, code with blanks, lines to order, pairs to match, etc.), correct answer(s), explanation, difficulty, source, and created date.
- **Source**: Where questions came from: pasted text, file, web address, image, AI generation, or manual entry, with the original reference (file name or address) and import date.
- **Test**: A saved, reusable, ordered set of questions on one topic, with a name, creation date, and how it was made (from bank or AI-generated). Holds its own copy of each question, so a bank question can be used in many tests without later edits affecting them.
- **Attempt**: One sitting of a test: start and end time, status (in progress, submitted, abandoned), the learner's answers, per-question results, and overall score in points.
- **Claude Request**: Work for Claude to do: its kind (generate test, propose questions, read screenshots, grade answers), topic, details or material, status, created date, and the results submitted for it.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: A learner can go from opening the app to answering the first question of a bank-built test in under 30 seconds and 5 interactions.
- **SC-002**: All ten question types can be created, answered, and graded, and each one is used in at least one end-to-end test run.
- **SC-003**: For a pasted or uploaded document containing clearly written questions with answers, at least 90% of the questions are detected with the correct type and answer before the user edits anything.
- **SC-004**: A learner can go from a saved request to a ready 20-question test with a single instruction in Claude Code, and 100% of the questions shown to the learner are gradable.
- **SC-005**: Results appear within 2 seconds of submission, apart from any answers waiting for self-marking or Claude's grading.
- **SC-006**: A saved test retaken later presents exactly the same set of questions, and past attempts show their original scores.
- **SC-007**: No saved data is lost after the app is closed and reopened, including an in-progress attempt.
- **SC-008**: Without Claude Code running, a user can still import written questions, build and take a test, and see graded results.
- **SC-009**: On a fresh machine with none of the required tools, a user following only the setup documentation can get the app running without looking anything up elsewhere.

## Assumptions

- Single user on a single machine. No accounts, sign-in, or sharing; anyone using the browser on that machine sees all data.
- "Upload doc" covers plain text, Markdown, Word, and PDF files. Other formats are out of scope for the first version.
- Web page import reads publicly reachable pages only. Pages that need a login, or that block automated reading, are not supported; the user can paste the text instead.
- Screenshot reading is used for text-based questions. Questions that depend on diagrams in the image are out of scope.
- The user has Claude Code installed and signed in on the same machine. Requests are fulfilled when the user asks Claude to do so, not automatically. Having the app start Claude Code itself is a possible later addition and is out of scope for the first version.
- Material in a request (uploads, existing questions, free-text answers) leaves the machine when Claude processes it. The app states this where requests are created.
- Size limits: up to 20 MB per uploaded file, up to 10 images or 10 web addresses per import, and up to 100 questions per test. These can be revisited in planning.
- Claude's grading of short-answer and fix-the-code questions is a best effort, which is why the learner can override it.
- Code in questions is displayed and compared as text. The app does not run the learner's code.
- Desktop browsers are the target; small-screen layouts are not a goal for the first version.
- Setup is supported on Windows 10 and 11 for the first version. Other operating systems are out of scope.
- The user's stated technology preferences (a .NET backend serving the browser front end, an Angular front end, and a SQL Server Express LocalDB database for questions and tests; this replaced SQLite, named in the original description, on 2026-12-22) are recorded here for the planning phase and do not shape the requirements above.
