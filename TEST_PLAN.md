# Test Plan

## Objective

Verify that numeric dollar amounts are converted accurately into words.

---

## Functional Test Cases

| Test Scenario | Input | Expected Output |
|------|------|------|
| Whole Number | 123 | ONE HUNDRED AND TWENTY-THREE DOLLARS |
| Decimal Number | 123.45 | ONE HUNDRED AND TWENTY-THREE DOLLARS AND FORTY-FIVE CENTS |
| Zero Value | 0 | ZERO DOLLARS |
| Single Dollar | 1 | ONE DOLLAR |
| Cents Only | 0.45 | FORTY-FIVE CENTS |
| Large Number | 1000000 | ONE MILLION DOLLARS |
| Invalid Negative Number | -10 | Validation/Error |

---

## Manual Testing Performed

The application was manually tested using multiple valid and invalid input combinations.

---

## UI Validation

Verified:

- Input field validation
- Button functionality
- Correct display of conversion results
- Error message handling

---

## Browser Testing

Application tested locally using:

- Google Chrome
- Microsoft Edge