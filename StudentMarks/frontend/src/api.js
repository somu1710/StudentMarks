// All calls to the C# API are in this file.
// The browser sends the login cookie by itself.

const SERVER_ERROR =
  "Cannot reach the marks server. " +
  "Check that the API and SQL Server are running.";

function createError(message, status) {
  const error = new Error(message);
  error.status = status;
  return error;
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

  if (response.status === 401) {
    throw createError(
      "Your session has ended. Log in again.",
      401
    );
  }

  if (response.status === 403) {
    throw createError(
      "You do not have permission to do this.",
      403
    );
  }

  if (response.status === 404) {
    throw createError(
      "No student has this roll number. " +
        "Check the number and try again.",
      404
    );
  }

  if (response.status === 400) {
    throw createError(
      "Each mark must be a whole number " +
        "from 0 to 100.",
      400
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

export async function login(userName, password) {
  try {
    return await sendJson(
      "/api/auth/login",
      "POST",
      { userName, password }
    );
  } catch (err) {
    if (err.status === 401 || err.status === 400) {
      throw createError(
        "Wrong user name or password.",
        err.status
      );
    }

    throw err;
  }
}

export function logout() {
  return send("/api/auth/logout", {
    method: "POST",
  });
}

// Returns null when nobody is logged in.
export async function getCurrentUser() {
  try {
    return await send("/api/auth/me");
  } catch (err) {
    if (err.status === 401) {
      return null;
    }

    throw err;
  }
}

export function getStudent(rollNumber) {
  return send("/api/students/" + rollNumber);
}

export function updateMarks(rollNumber, marks) {
  return sendJson(
    "/api/students/" + rollNumber + "/marks",
    "PUT",
    marks
  );
}
