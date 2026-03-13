function calculateGrades() {
  const rows = document.querySelectorAll("#gradeTable tbody tr");

  rows.forEach((row) => {
    const midterm = parseFloat(row.cells[2].textContent);
    const finalExam = parseFloat(row.cells[3].textContent);
    const gradeCell = row.querySelector(".letter-grade");

    const average = midterm * 0.4 + finalExam * 0.6;

    let letterGrade = "";

    if (finalExam < 35) {
      letterGrade = "FF";
    } else if (average >= 90) {
      letterGrade = "AA";
    } else if (average >= 85) {
      letterGrade = "BA";
    } else if (average >= 80) {
      letterGrade = "BB";
    } else if (average >= 75) {
      letterGrade = "CB";
    } else if (average >= 70) {
      letterGrade = "CC";
    } else if (average >= 65) {
      letterGrade = "DC";
    } else if (average >= 60) {
      letterGrade = "DD";
    } else if (average >= 50) {
      letterGrade = "FD";
    } else {
      letterGrade = "FF";
    }

    gradeCell.textContent = letterGrade;
  });
}
