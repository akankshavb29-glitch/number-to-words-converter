# Design Decisions

## Architecture Choice

ASP.NET Core MVC was selected because it provides:

- Backend server-side processing
- Web UI support
- Clean separation of concerns
- Easy maintainability

---

## Service-Based Design

The conversion logic was placed inside a dedicated service class.

Benefits:

- Better code organization
- Improved maintainability
- Easier future testing
- Reusable business logic

---

## Number Conversion Approach

A custom chunk-based algorithm was implemented.

The number is divided into groups such as:

- Hundreds
- Thousands
- Millions
- Billions

Each group is processed independently and combined into the final output.

---

## Error Handling

Negative values are rejected using validation and exception handling.

---

## UI Design

Bootstrap was used to provide:

- Responsive layout
- Simple user interaction
- Professional appearance

---

## External Libraries

No external number-to-word conversion packages were used in order to comply with the assignment requirements.