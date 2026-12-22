// Changes a mark from 0 to 100 into words.
// Example: 94 becomes "Ninety four".

const SMALL = [
  "zero", "one", "two", "three", "four",
  "five", "six", "seven", "eight", "nine",
  "ten", "eleven", "twelve", "thirteen",
  "fourteen", "fifteen", "sixteen",
  "seventeen", "eighteen", "nineteen",
];

const TENS = [
  "", "", "twenty", "thirty", "forty",
  "fifty", "sixty", "seventy", "eighty",
  "ninety",
];

export function markInWords(mark) {
  let words = "";

  if (mark === 100) {
    words = "one hundred";
  } else if (mark < 20) {
    words = SMALL[mark];
  } else {
    // 94: tens is 9, ones is 4
    const tens = Math.floor(mark / 10);
    const ones = mark % 10;

    words = TENS[tens];

    if (ones > 0) {
      words = words + " " + SMALL[ones];
    }
  }

  // First letter in capital.
  return words[0].toUpperCase() + words.slice(1);
}
