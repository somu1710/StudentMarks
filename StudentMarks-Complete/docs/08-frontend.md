# 8. Frontend (React)

Folder: `frontend/src`

## React in four ideas

1. **Component:** a function that returns HTML (JSX).
   Like a Lego block.
2. **Props:** values that a parent gives to a child.
   The child cannot change them.
3. **State** (`useState`): values that change. When
   state changes, React draws the component again.
4. **Effect** (`useEffect`): code that runs after
   drawing, for example an API call.

## The tree

```
App
 |-- LoginForm           not logged in
 |-- HomePage            logged in
      |-- Board          blackboard and menu
      |    |-- SearchForm
      |    |-- ChalkDrawings
      |-- ResultPage
      |    |-- StudentDetails
      |    |-- MarksTable
      |    |-- MarksHistory
      |    |-- StudentForm (edit)
      |-- ClassListPage
      |    |-- StudentForm (add)
      |-- DashboardPage
      |-- UploadPage
      |-- AskPage
      |-- PasswordPage
```

Data goes **down** with props. Events go **up** with
functions, such as `onSaved`.

## Files without a screen

**main.jsx** - the start. Puts `App` into the page.

**api.js**
- What: all calls to the C# API.
- Why: one place. If the address changes, one file
  changes. Components do not use `fetch`.
- How: `send` checks the status code. For an error it
  takes the message from the API (`detail` or
  `errors`) and throws it. For an expired login it
  calls `onSessionEnd`, and App shows the login page.

**useAction.js**
- What: a **custom hook**.
- Why: every page needs "busy" and "error". Without it,
  the same `try`, `catch`, `finally` is in eight
  components.
- How:

```jsx
const { busy, error, run } = useAction();

await run(async () => {
  await deleteStudent(1001);
});
```

**markInWords.js** - changes 94 to "Ninety four".
`Math.floor(94 / 10)` is 9 and `94 % 10` is 4.

**vite.config.js** - the browser calls `/api` on port
5173. Vite passes it to the C# API on 5080. So the
browser sees one address, and **CORS** is not needed.

**styles.css** - colours, board, table, buttons.

**pages.css** - menu, teacher pages, printing.

**start-dev.cmd** - Visual Studio runs it on F5. It
installs packages one time and starts Vite.

**StudentMarks.Web.esproj** - shows React in Solution
Explorer.

## Components

**App** - asks the API "who is logged in?" and shows
`LoginForm` or `HomePage`.

**LoginForm** - user name and password. The values are
in state. This is called a **controlled input**.

**HomePage** - the menu and the open page. The state
`page` has the name of the open page. A big app uses
the package React Router for this.

**Board** - the blackboard. `children` is whatever the
parent puts inside it.

**ChalkDrawings** - SVG drawings. The group decides
which ones.

**SearchForm** - the four digit boxes.

**ErrorMessage** - one place for red messages.
`role="alert"` makes a screen reader read it.

**ResultPage** - result of one student. Print, edit
and delete buttons. `window.print()` opens the print
window, where you can choose "Save as PDF". The
`@media print` part of `pages.css` hides the board and
the buttons. No PDF package is needed.

**StudentDetails** - name, attendance, total.

**MarksTable** - the marks. `draft` keeps the typed
values. The real marks change only after the API saves
them. So Cancel is easy.

**MarksHistory** - "Changed marks". The API sends UTC
time and the browser shows India time.

**StudentForm** - one form for add and edit. If
`student` is null, it adds.

**ClassListPage** - filters, table and pages. All
filters are in one state object, `query`. When it
changes, `useEffect` loads the list.

Look at the variable `old`. You click page 2, then
page 3 quickly. If the answer of page 2 comes last, it
would show the wrong page. `old = true` ignores it.

**DashboardPage** - one API call, two tables.

**UploadPage** - `FormData` sends the file. The sample
file is made in the browser with `Blob`.

**AskPage** - question and answer.

**PasswordPage** - checks that both new passwords are
the same, then calls the API.

## Three things that confuse beginners

**1. The `key` in a list**

```jsx
{items.map((item) => (
  <tr key={item.rollNumber}>
```

React uses it to know which row is which. Use an id,
not the position.

**2. Never change state directly**

```jsx
// WRONG
marks.tamil = 90;

// RIGHT: make a copy
setMarks({ ...marks, tamil: 90 });
```

**3. Hiding a button is not security**

`isTeacher` only makes the page clean. A student can
call the API with Postman. `[Authorize]` in C# is the
real check.

## Interview questions

1. Props and state: what is the difference?
2. When does `useEffect` run? What does `[]` mean?
3. What is a custom hook?
4. Why does a list need a `key`?
5. What is CORS? Why do we not need it here?
