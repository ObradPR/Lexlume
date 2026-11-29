export class Constants {
  // RegEx
  static REGEX_PASSWORD = /^(?=.*[A-Z])(?=.*[a-z])(?=.*\d)(?=.*[^a-zA-Z0-9]).{8,}$/;

  // Messages
  static SUCCESS_MESSAGE = "Successfully done.";
  static WARNING_MESSAGE = "Please check your input.";
  static DANGER_MESSAGE = "Something went wrong.";
  static INFO_MESSAGE = "Information.";

  // Errors
  static ERROR_BAD_REQUEST = "Bad request";
  static ERROR_UNAUTHORIZED = "Unauthorized";
  static ERROR_FORBIDDEN = "Forbidden";
  static ERROR_NOT_FOUND = "Not found";
  static ERROR_VALIDATION = "Validation error";
  static ERROR_SERVER = "Server error";
  static ERROR_SERVER_MESSAGE =
    "Something unexpected went wrong. Please contact administrator for more information.";

  // Font
  static APP_FONT = "Roboto, sans-serif";
}

export class RouteConstants {
  static TITLE = "Lexlume";

  // Error Pages
  static ROUTE_NOT_FOUND = "not-found";
  static TITLE_NOT_FOUND = "Not Found | " + this.TITLE;

  static ROUTE_UNAUTHORIZED = "unauthorized";
  static TITLE_UNAUTHORIZED = "Unauthorized | " + this.TITLE;

  // Auth
  static ROUTE_AUTH = "auth";

  static ROUTE_LOG_IN = "log-in";
  static TITLE_LOG_IN = "Log In | " + this.TITLE;
  static ROUTE_REGISTER = "register";
  static TITLE_REGISTER = "Register | " + this.TITLE;

  // Admin
  static ROUTE_ADMIN = "admin";
  static TITLE_ADMIN = "Admin";

  // Pages
  static ROUTE_HOME = "";
  static TITLE_HOME = "Home | " + this.TITLE;
}
