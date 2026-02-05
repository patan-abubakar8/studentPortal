/* =========================================================
   COMMON MESSAGE HANDLER
========================================================= */
function showMessage(el, message, isSuccess) {
    el.classList.remove("d-none", "text-success", "text-danger");
    el.classList.add(isSuccess ? "text-success" : "text-danger");
    el.innerText = message;
}

/* =========================================================
   SETUP (single source of truth)
========================================================= */
const form = document.getElementById("courseForm");

// hidden CourseId
const courseIdInput = form.querySelector('input[name="CourseId"]');
let currentCourseId = courseIdInput && courseIdInput.value
    ? parseInt(courseIdInput.value)
    : 0;

// antiforgery token
const tokenInput = document.querySelector(
    'input[name="__RequestVerificationToken"]'
);
const antiForgeryToken = tokenInput ? tokenInput.value : "";

// message containers
const courseMsg = document.getElementById("courseMessage");
const scheduleMsg = document.getElementById("scheduleMessage");

/* =========================================================
   SAVE / UPDATE COURSE
========================================================= */
document.getElementById("saveCourseBtn").addEventListener("click", async (e) => {
    e.preventDefault();

    courseMsg.classList.add("d-none");

    const url = currentCourseId > 0
        ? "/Admin/UpdateCourse"
        : "/Admin/CreateCourse";

    const res = await fetch(url, {
        method: "POST",
        headers: {
            "RequestVerificationToken": antiForgeryToken
        },
        body: new FormData(form)
    });

    if (!res.ok) {
        const errorText = await res.text();
        showMessage(
            courseMsg,
            errorText || "Failed to save course.",
            false
        );
        return;
    }

    // Create returns JSON, Update may return empty OK
    let data = {};
    try {
        data = await res.json();
    } catch {
        // ignore (UpdateCourse returns Ok())
    }

    // set CourseId after create
    if (currentCourseId === 0 && data.courseId) {
        currentCourseId = data.courseId;
        courseIdInput.value = currentCourseId;
    }

    showMessage(
        courseMsg,
        currentCourseId > 0
            ? "Course saved successfully."
            : "Course created successfully.",
        true
    );
});

/* =========================================================
   ADD SCHEDULE
========================================================= */
document.getElementById("addScheduleBtn").addEventListener("click", async (e) => {
    e.preventDefault();

    scheduleMsg.classList.add("d-none");

    if (!currentCourseId || currentCourseId <= 0) {
        showMessage(
            scheduleMsg,
            "Please save the course first.",
            false
        );
        return;
    }

    const date = document.getElementById("scheduleDate").value;
    const startTime = document.getElementById("startTime").value;
    const endTime = document.getElementById("endTime").value;

    if (!date || !startTime || !endTime) {
        showMessage(
            scheduleMsg,
            "All schedule fields are required.",
            false
        );
        return;
    }

    const body =
        `CourseId=${currentCourseId}` +
        `&Date=${encodeURIComponent(date)}` +
        `&StartTime=${encodeURIComponent(startTime)}` +
        `&EndTime=${encodeURIComponent(endTime)}`;

    const res = await fetch("/Admin/AddSchedule", {
        method: "POST",
        headers: {
            "Content-Type": "application/x-www-form-urlencoded",
            "RequestVerificationToken": antiForgeryToken
        },
        body
    });

    if (!res.ok) {
        const errorText = await res.text();
        showMessage(
            scheduleMsg,
            errorText || "Failed to add schedule.",
            false
        );
        return;
    }

    showMessage(
        scheduleMsg,
        "Schedule added successfully.",
        true
    );

    // simple + safe for now
    setTimeout(() => location.reload(), 700);
});

/* =========================================================
   DELETE SCHEDULE
========================================================= */
async function deleteSchedule(scheduleId) {
    if (!confirm("Are you sure you want to delete this schedule?"))
        return;

    const res = await fetch("/Admin/DeleteSchedule", {
        method: "POST",
        headers: {
            "Content-Type": "application/x-www-form-urlencoded",
            "RequestVerificationToken": antiForgeryToken
        },
        body: `scheduleId=${scheduleId}`
    });

    if (res.ok) {
        location.reload();
    }
}
