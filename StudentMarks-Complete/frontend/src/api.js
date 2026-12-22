// All calls to the C# API are in this file.
// The browser sends the login cookie by itself.

const SERVER_ERROR =
  "Cannot reach the marks server. " +
  "Check that the API and SQL Server are running.";

// App.jsx puts a function here. We call it when
// the login has expired.
let onSessionEnd = null;

export function setSessionEndHandler(handler) {
  onSessionEnd = handler;
}

function createError(message, status) {
  const error = new Error(message);
  error.status = status;
  return error;
}

// The API sends the reason in "detail", or in
// "errors" when a value is not valid.
async function readMessage(response) {
  let body;

  try {
    body = await response.json();
  } catch {
    return "";
  }

  if (body.errors) {
    const lists = Object.values(body.errors);

    if (lists.length > 0) {
      return lists[0][0];
    }
  }

  return body.detail || "";
}

async function send(url, options) {
  let response;

  try {
    response = await fetch(url, options);
  } catch {
    throw createError(SERVER_ERROR, 0);
  }

  // 204 means success with no data.
  if (response.status === 204) {
    return null;
  }

  if (response.ok) {
    return response.json();
  }

  const message = await readMessage(response);

  if (message) {
    throw createError(message, response.status);
  }

  if (response.status === 401) {
    if (onSessionEnd) {
      onSessionEnd(
        "Your session has ended. Log in again."
      );
    }

    throw createError("Log in again.", 401);
  }

  if (response.status === 403) {
    throw createError(
      "You do not have permission to do this.",
      403
    );
  }

  throw createError(SERVER_ERROR, response.status);
}

function sendJson(url, method, data) {
  return send(url, {
    method: method,
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify(data),
  });
}

// ---------- Login ----------

export function login(userName, password) {
  return sendJson("/api/auth/login", "POST", {
    userName,
    password,
  });
}

export function logout() {
  return send("/api/auth/logout", {
    method: "POST",
  });
}

// Returns null when nobody is logged in.
export async function getCurrentUser() {
  const response = await fetch(
    "/api/auth/me"
  ).catch(() => null);

  if (response && response.ok) {
    return response.json();
  }

  if (response && response.status === 401) {
    return null;
  }

  throw createError(SERVER_ERROR, 0);
}

export function changePassword(
  currentPassword,
  newPassword
) {
  return sendJson("/api/auth/password", "PUT", {
    currentPassword,
    newPassword,
  });
}

// ---------- Students ----------

export function searchStudents(query) {
  // URLSearchParams changes special letters, so
  // "Maths Biology" is safe inside a URL.
  const values = new URLSearchParams(query);
  return send("/api/students?" + values);
}

export function getStudent(rollNumber) {
  return send("/api/students/" + rollNumber);
}

export function createStudent(student) {
  return sendJson("/api/students", "POST", student);
}

export function updateStudent(rollNumber, details) {
  return sendJson(
    "/api/students/" + rollNumber,
    "PUT",
    details
  );
}

export function deleteStudent(rollNumber) {
  return send("/api/students/" + rollNumber, {
    method: "DELETE",
  });
}

// ---------- Marks ----------

export function updateMarks(rollNumber, marks) {
  return sendJson(
    "/api/students/" + rollNumber + "/marks",
    "PUT",
    marks
  );
}

export function getHistory(rollNumber) {
  return send(
    "/api/students/" + rollNumber + "/history"
  );
}

export function importMarks(file) {
  // FormData sends a file. The browser adds the
  // correct Content-Type by itself.
  const form = new FormData();
  form.append("file", file);

  return send("/api/marks/import", {
    method: "POST",
    body: form,
  });
}

// ---------- Teacher pages ----------

export function getDashboard() {
  return send("/api/dashboard");
}

export function askQuestion(question) {
  return sendJson("/api/assistant", "POST", {
    question,
  });
}
