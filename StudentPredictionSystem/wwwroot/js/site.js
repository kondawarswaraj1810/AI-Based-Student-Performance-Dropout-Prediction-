/**
 * EduPredict AI - Frontend Controller & Real-Time Visualization
 */

let performanceRadarChart = null;
let studentBarChart = null;
let debounceTimer = null;

document.addEventListener('DOMContentLoaded', () => {
    initTheme();
    initDateDisplay();
    initSyncedSliders();
    initRadarChart();
    initStudentBarChart();
    initStudentChartTabs();
    initCreateStudentWorkflow();
    initSampleProfiles();
    initWhatIfSimulator();
    initRosterFilters();
    initRadialMeterAnimation();
    initTargetGpaSolver();
    initStudyPlanModal();
    initBatchUpload();
    initCohortAnalytics();
});

/* ==========================================================================
   Theme Management (Dark / Light)
   ========================================================================== */
function initTheme() {
    const savedTheme = localStorage.getItem('edupredict_theme') || 'dark';
    document.documentElement.setAttribute('data-theme', savedTheme);

    const toggleBtn = document.getElementById('themeToggleBtn');
    if (toggleBtn) {
        toggleBtn.addEventListener('click', () => {
            const current = document.documentElement.getAttribute('data-theme');
            const next = current === 'dark' ? 'light' : 'dark';
            document.documentElement.setAttribute('data-theme', next);
            localStorage.setItem('edupredict_theme', next);
            updateChartTheme(next);
            showToast(`Theme switched to ${next.toUpperCase()} mode`);
        });
    }
}

function initDateDisplay() {
    const dateEl = document.getElementById('currentDateDisplay');
    if (dateEl) {
        const now = new Date();
        dateEl.textContent = now.toLocaleDateString('en-US', { month: 'short', day: 'numeric', year: 'numeric' });
    }
}

/* ==========================================================================
   Range Sliders & Inputs Synchronization
   ========================================================================== */
function initSyncedSliders() {
    const pairs = [
        { slider: 'attendanceSlider', input: 'attendanceInput', badge: 'attendanceBadge' },
        { slider: 'marksSlider', input: 'marksInput', badge: 'marksBadge' },
        { slider: 'midtermSlider', input: 'midtermInput', badge: 'midtermBadge' },
        { slider: 'assignmentSlider', input: 'assignmentInput', badge: 'assignmentBadge' },
        { slider: 'studyHoursSlider', input: 'studyHoursInput', badge: 'studyHoursBadge' },
        { slider: 'participationSlider', input: 'participationInput', badge: 'participationBadge' }
    ];

    pairs.forEach(({ slider, input, badge }) => {
        const sliderEl = document.getElementById(slider);
        const inputEl = document.getElementById(input);
        const badgeEl = document.getElementById(badge);

        if (sliderEl && inputEl) {
            sliderEl.addEventListener('input', (e) => {
                inputEl.value = e.target.value;
                if (badgeEl) badgeEl.textContent = e.target.value;
                checkAttendanceThreshold();
                triggerLiveRecalculation();
            });

            inputEl.addEventListener('input', (e) => {
                let val = parseFloat(e.target.value);
                if (isNaN(val)) val = 0;
                sliderEl.value = val;
                if (badgeEl) badgeEl.textContent = val;
                checkAttendanceThreshold();
                triggerLiveRecalculation();
            });
        }
    });

    checkAttendanceThreshold();
}

function checkAttendanceThreshold() {
    const attInput = document.getElementById('attendanceInput');
    const attNotice = document.getElementById('attendanceNotice');
    if (!attInput || !attNotice) return;

    const val = parseFloat(attInput.value) || 0;
    if (val < 75.0) {
        attNotice.classList.add('alert');
        attNotice.innerHTML = `⚠️ <strong style="color:var(--danger)">Alert:</strong> Under 75% threshold — examination debarment risk`;
    } else {
        attNotice.classList.remove('alert');
        attNotice.innerHTML = `✓ Eligible for examinations (Requires ≥ 75.0%)`;
    }
}

/* ==========================================================================
   Live AJAX Recalculation
   ========================================================================== */
function triggerLiveRecalculation() {
    clearTimeout(debounceTimer);
    debounceTimer = setTimeout(() => {
        const studentPayload = collectFormData();
        if (!studentPayload.studentName) return;

        fetch('/Home/QuickAnalyze?save=false', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json'
            },
            body: JSON.stringify(studentPayload)
        })
        .then(res => res.json())
        .then(data => {
            if (data.success && data.result) {
                updateDashboardWithResult(data.result);
                if (data.classStats) {
                    updateClassStats(data.classStats);
                }
            }
        })
        .catch(err => {
            console.warn('Real-time analysis background sync:', err);
        });
    }, 280);
}

function collectFormData() {
    return {
        studentName: document.getElementById('studentNameInput')?.value || "Current Student",
        studentId: document.getElementById('studentIdInput')?.value || "STU-001",
        department: document.getElementById('departmentSelect')?.value || "Computer Science",
        semester: document.getElementById('semesterSelect')?.value || "Semester 4",
        attendance: parseFloat(document.getElementById('attendanceInput')?.value) || 0,
        marks: parseFloat(document.getElementById('marksInput')?.value) || 0,
        midtermScore: parseFloat(document.getElementById('midtermInput')?.value) || 0,
        assignmentScore: parseFloat(document.getElementById('assignmentInput')?.value) || 0,
        studyHoursPerWeek: parseFloat(document.getElementById('studyHoursInput')?.value) || 0,
        previousGpa: parseFloat(document.getElementById('previousGpaInput')?.value) || 0,
        participationScore: parseFloat(document.getElementById('participationInput')?.value) || 0
    };
}

/* ==========================================================================
   Radial Score Gauge Animation
   ========================================================================== */
function initRadialMeterAnimation() {
    const circle = document.getElementById('radialProgressCircle');
    if (!circle) return;

    const initialScore = parseFloat(circle.getAttribute('data-score')) || 0;
    setRadialScore(initialScore);
}

function setRadialScore(score) {
    const circle = document.getElementById('radialProgressCircle');
    const scoreVal = document.getElementById('radialScoreValue');
    if (!circle || !scoreVal) return;

    const radius = 50;
    const circumference = 2 * Math.PI * radius; // ~314.16

    circle.style.strokeDasharray = `${circumference} ${circumference}`;
    const offset = circumference - (Math.min(100, Math.max(0, score)) / 100) * circumference;
    circle.style.strokeDashoffset = offset;

    // Color gradient stroke based on score
    if (score >= 80) circle.style.stroke = '#10b981'; // Emerald
    else if (score >= 65) circle.style.stroke = '#3b82f6'; // Blue
    else if (score >= 50) circle.style.stroke = '#f59e0b'; // Amber
    else circle.style.stroke = '#ef4444'; // Red

    scoreVal.textContent = Math.round(score);
}

/* ==========================================================================
   Radar Performance Chart (Chart.js)
   ========================================================================== */
function initRadarChart() {
    const ctx = document.getElementById('performanceRadarCanvas');
    if (!ctx) return;

    const isDark = document.documentElement.getAttribute('data-theme') === 'dark';
    const gridColor = isDark ? 'rgba(255, 255, 255, 0.1)' : 'rgba(0, 0, 0, 0.08)';
    const textColor = isDark ? '#94a3b8' : '#64748b';

    const currentStudentData = [
        parseFloat(document.getElementById('marksInput')?.value) || 75,
        parseFloat(document.getElementById('midtermInput')?.value) || 70,
        parseFloat(document.getElementById('assignmentInput')?.value) || 80,
        parseFloat(document.getElementById('attendanceInput')?.value) || 85,
        Math.min(100, ((parseFloat(document.getElementById('studyHoursInput')?.value) || 12) / 20) * 100),
        parseFloat(document.getElementById('participationInput')?.value) || 75
    ];

    const cohortBenchmark = [72, 68, 75, 80, 60, 70];

    performanceRadarChart = new Chart(ctx, {
        type: 'radar',
        data: {
            labels: ['Final Exam', 'Midterm', 'Assignments', 'Attendance', 'Study Effort', 'Participation'],
            datasets: [
                {
                    label: 'Current Student',
                    data: currentStudentData,
                    backgroundColor: 'rgba(99, 102, 241, 0.25)',
                    borderColor: '#6366f1',
                    borderWidth: 2.5,
                    pointBackgroundColor: '#6366f1',
                    pointBorderColor: '#ffffff',
                    pointHoverBackgroundColor: '#ffffff',
                    pointHoverBorderColor: '#6366f1'
                },
                {
                    label: 'Cohort Benchmark',
                    data: cohortBenchmark,
                    backgroundColor: 'rgba(14, 165, 233, 0.1)',
                    borderColor: '#0ea5e9',
                    borderWidth: 1.5,
                    borderDash: [4, 4],
                    pointBackgroundColor: '#0ea5e9',
                    pointBorderColor: '#ffffff'
                }
            ]
        },
        options: {
            responsive: true,
            maintainAspectRatio: false,
            scales: {
                r: {
                    angleLines: { color: gridColor },
                    grid: { color: gridColor },
                    pointLabels: {
                        color: textColor,
                        font: { family: "'Plus Jakarta Sans', sans-serif", size: 11, weight: '600' }
                    },
                    suggestedMin: 0,
                    suggestedMax: 100,
                    ticks: {
                        display: false,
                        stepSize: 20
                    }
                }
            },
            plugins: {
                legend: {
                    position: 'bottom',
                    labels: {
                        color: textColor,
                        font: { family: "'Plus Jakarta Sans', sans-serif", size: 12, weight: '500' },
                        usePointStyle: true,
                        boxWidth: 8
                    }
                },
                tooltip: {
                    backgroundColor: 'rgba(15, 23, 42, 0.9)',
                    titleFont: { family: "'Plus Jakarta Sans', sans-serif" },
                    bodyFont: { family: "'JetBrains Mono', monospace" }
                }
            }
        }
    });
}

function updateChartTheme(theme) {
    const isDark = theme === 'dark';
    const gridColor = isDark ? 'rgba(255, 255, 255, 0.1)' : 'rgba(0, 0, 0, 0.08)';
    const textColor = isDark ? '#94a3b8' : '#475569';

    if (performanceRadarChart) {
        performanceRadarChart.options.scales.r.angleLines.color = gridColor;
        performanceRadarChart.options.scales.r.grid.color = gridColor;
        performanceRadarChart.options.scales.r.pointLabels.color = textColor;
        performanceRadarChart.options.plugins.legend.labels.color = textColor;
        performanceRadarChart.update();
    }

    [studentBarChart, deptComparisonChart, cohortTrendLineChart, riskDistributionBarChart].forEach(ch => {
        if (!ch) return;
        if (ch.options.scales?.x) {
            ch.options.scales.x.ticks.color = textColor;
            if (ch.options.scales.x.grid) ch.options.scales.x.grid.color = gridColor;
        }
        if (ch.options.scales?.y) {
            ch.options.scales.y.ticks.color = textColor;
            if (ch.options.scales.y.grid) ch.options.scales.y.grid.color = gridColor;
        }
        if (ch.options.plugins?.legend?.labels) {
            ch.options.plugins.legend.labels.color = textColor;
        }
        ch.update();
    });

    if (gradeDistributionChart) {
        gradeDistributionChart.options.plugins.legend.labels.color = textColor;
        gradeDistributionChart.data.datasets[0].borderColor = isDark ? '#141c2e' : '#ffffff';
        gradeDistributionChart.update();
    }
}

function updateRadarChartData(student) {
    if (!performanceRadarChart) return;

    const marks = parseFloat(student.marks) || 0;
    const midterm = parseFloat(student.midtermScore) || 0;
    const assignment = parseFloat(student.assignmentScore) || 0;
    const attendance = parseFloat(student.attendance) || 0;
    const study = Math.min(100, ((parseFloat(student.studyHoursPerWeek) || 0) / 20) * 100);
    const participation = parseFloat(student.participationScore) || 0;

    performanceRadarChart.data.datasets[0].data = [marks, midterm, assignment, attendance, study, participation];
    performanceRadarChart.update();
    updateStudentBarChartData(student);
}

/* ==========================================================================
   Student Metric Breakdown Bar Chart & View Tabs
   ========================================================================== */
function initStudentBarChart() {
    const ctx = document.getElementById('studentBarChartCanvas');
    if (!ctx || typeof Chart === 'undefined') return;

    const isDark = document.documentElement.getAttribute('data-theme') !== 'light';
    const gridColor = isDark ? 'rgba(255, 255, 255, 0.08)' : 'rgba(0, 0, 0, 0.07)';
    const textColor = isDark ? '#94a3b8' : '#475569';

    const studentData = [
        parseFloat(document.getElementById('marksInput')?.value) || 75,
        parseFloat(document.getElementById('midtermInput')?.value) || 70,
        parseFloat(document.getElementById('assignmentInput')?.value) || 80,
        parseFloat(document.getElementById('attendanceInput')?.value) || 85,
        Math.min(100, ((parseFloat(document.getElementById('studyHoursInput')?.value) || 12) / 20) * 100),
        parseFloat(document.getElementById('participationInput')?.value) || 75
    ];

    const cohortBenchmark = [72, 68, 75, 80, 60, 70];

    studentBarChart = new Chart(ctx, {
        type: 'bar',
        data: {
            labels: ['Final Exam', 'Midterm', 'Assignments', 'Attendance', 'Study Effort', 'Participation'],
            datasets: [
                {
                    label: 'Student Score (%)',
                    data: studentData,
                    backgroundColor: [
                        'rgba(99, 102, 241, 0.85)',
                        'rgba(139, 92, 246, 0.85)',
                        'rgba(14, 165, 233, 0.85)',
                        'rgba(16, 185, 129, 0.85)',
                        'rgba(245, 158, 11, 0.85)',
                        'rgba(236, 72, 153, 0.85)'
                    ],
                    borderRadius: 6,
                    borderSkipped: false
                },
                {
                    label: 'Cohort Benchmark (%)',
                    data: cohortBenchmark,
                    backgroundColor: 'rgba(148, 163, 184, 0.28)',
                    borderColor: '#94a3b8',
                    borderWidth: 1,
                    borderRadius: 6
                }
            ]
        },
        options: {
            responsive: true,
            maintainAspectRatio: false,
            scales: {
                x: {
                    ticks: { color: textColor, font: { family: "'Plus Jakarta Sans', sans-serif", size: 11, weight: '600' } },
                    grid: { display: false }
                },
                y: {
                    min: 0,
                    max: 100,
                    ticks: { color: textColor, font: { family: "'JetBrains Mono', monospace", size: 10 } },
                    grid: { color: gridColor }
                }
            },
            plugins: {
                legend: {
                    position: 'bottom',
                    labels: { color: textColor, font: { family: "'Plus Jakarta Sans', sans-serif", size: 11 }, usePointStyle: true, boxWidth: 8 }
                },
                tooltip: {
                    backgroundColor: 'rgba(15, 23, 42, 0.92)'
                }
            }
        }
    });
}

function updateStudentBarChartData(student) {
    if (!studentBarChart) return;
    const marks = parseFloat(student.marks) || 0;
    const midterm = parseFloat(student.midtermScore) || 0;
    const assignment = parseFloat(student.assignmentScore) || 0;
    const attendance = parseFloat(student.attendance) || 0;
    const study = Math.min(100, ((parseFloat(student.studyHoursPerWeek) || 0) / 20) * 100);
    const participation = parseFloat(student.participationScore) || 0;

    studentBarChart.data.datasets[0].data = [marks, midterm, assignment, attendance, study, participation];
    studentBarChart.update();
}

function initStudentChartTabs() {
    const tabBtns = document.querySelectorAll('#studentChartTabs .chart-tab-btn');
    const barWrap = document.getElementById('studentBarWrap');
    const radarWrap = document.getElementById('studentRadarWrap');
    if (!tabBtns.length || !barWrap || !radarWrap) return;

    tabBtns.forEach(btn => {
        btn.addEventListener('click', () => {
            tabBtns.forEach(b => b.classList.remove('active'));
            btn.classList.add('active');
            const view = btn.getAttribute('data-chart-view');

            if (view === 'bar') {
                barWrap.style.display = 'block';
                radarWrap.style.display = 'none';
            } else if (view === 'radar') {
                barWrap.style.display = 'none';
                radarWrap.style.display = 'block';
            } else {
                barWrap.style.display = 'block';
                radarWrap.style.display = 'block';
            }

            if (studentBarChart) studentBarChart.resize();
            if (performanceRadarChart) performanceRadarChart.resize();
        });
    });
}

/* ==========================================================================
   Dashboard UI Synchronizer
   ========================================================================== */
function updateDashboardWithResult(result) {
    // 1. Radial Meter
    setRadialScore(result.compositeScore);

    // 2. Grade & Category
    const gradeBadge = document.getElementById('gradeLetterBadge');
    if (gradeBadge) {
        gradeBadge.textContent = result.gradeLetter;
        gradeBadge.className = `prognosis-grade-badge grade-${result.gradeLetter.replace('+', '-plus')}`;
    }

    const catEl = document.getElementById('performanceCategoryText');
    if (catEl) catEl.textContent = result.performanceCategory;

    const nameSub = document.getElementById('prognosisStudentName');
    if (nameSub) nameSub.textContent = `${result.studentName} (${result.studentId})`;

    // 3. Risk Pill
    const riskPill = document.getElementById('dropoutRiskPill');
    if (riskPill) {
        riskPill.className = `risk-indicator-pill risk-pill-${result.dropoutRisk}`;
        riskPill.innerHTML = `● ${result.dropoutRisk} Risk Tier`;
    }

    // 4. KPI Metrics
    const gpa4 = document.getElementById('projectedGpa4');
    if (gpa4) gpa4.textContent = result.projectedGpa4.toFixed(2);

    const gpa10 = document.getElementById('projectedGpa10');
    if (gpa10) gpa10.textContent = `${result.projectedGpa10.toFixed(1)} / 10.0`;

    const passProbVal = document.getElementById('passingProbValue');
    if (passProbVal) passProbVal.textContent = `${result.passingProbability.toFixed(1)}%`;

    const passProbFill = document.getElementById('passingProbProgress');
    if (passProbFill) {
        passProbFill.style.width = `${Math.min(100, result.passingProbability)}%`;
        passProbFill.style.background = result.passingProbability >= 70 ? 'var(--success)' : result.passingProbability >= 50 ? 'var(--warning)' : 'var(--danger)';
    }

    const consistencyVal = document.getElementById('consistencyIndexValue');
    if (consistencyVal) consistencyVal.textContent = `${result.consistencyScore}%`;

    // 5. Eligibility Banner
    const eligBanner = document.getElementById('attendanceEligibilityBanner');
    if (eligBanner) {
        eligBanner.className = `eligibility-banner ${result.isEligibleForExam ? 'eligible' : 'debarment'}`;
        eligBanner.innerHTML = `
            <svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" style="flex-shrink:0;">
                ${result.isEligibleForExam 
                    ? '<path d="M22 11.08V12a10 10 0 1 1-5.93-9.14"/><polyline points="22 4 12 14.01 9 11.01"/>' 
                    : '<circle cx="12" cy="12" r="10"/><line x1="12" y1="8" x2="12" y2="12"/><line x1="12" y1="16" x2="12.01" y2="16"/>'}
            </svg>
            <div>
                <strong>${result.isEligibleForExam ? 'Examination Clearance Confirmed' : 'Action Required: Exam Debarment Warning'}</strong>
                <p style="margin-top:0.2rem; font-size:0.83rem;">${result.eligibilityNotice}</p>
            </div>
        `;
    }

    // 6. Diagnostics lists
    renderList('strengthsList', result.keyStrengths, '✓', 'var(--success)');
    renderList('bottlenecksList', result.criticalBottlenecks, '⚠', 'var(--warning)');
    renderRoadmap('roadmapStepsList', result.recommendedActions);

    // 7. Update Radar Chart
    updateRadarChartData({
        marks: parseFloat(document.getElementById('marksInput')?.value) || 0,
        midtermScore: parseFloat(document.getElementById('midtermInput')?.value) || 0,
        assignmentScore: parseFloat(document.getElementById('assignmentInput')?.value) || 0,
        attendance: parseFloat(document.getElementById('attendanceInput')?.value) || 0,
        studyHoursPerWeek: parseFloat(document.getElementById('studyHoursInput')?.value) || 0,
        participationScore: parseFloat(document.getElementById('participationInput')?.value) || 0
    });
}

function renderList(elementId, items, bulletChar, bulletColor) {
    const listEl = document.getElementById(elementId);
    if (!listEl) return;
    listEl.innerHTML = '';
    (items || []).forEach(item => {
        const li = document.createElement('li');
        li.className = 'diagnostic-item';
        li.innerHTML = `<span style="color:${bulletColor}; font-weight:bold; margin-right:4px;">${bulletChar}</span> <span>${item}</span>`;
        listEl.appendChild(li);
    });
}

function renderRoadmap(elementId, actions) {
    const listEl = document.getElementById(elementId);
    if (!listEl) return;
    listEl.innerHTML = '';
    (actions || []).forEach((act, idx) => {
        const step = document.createElement('div');
        step.className = 'roadmap-step';
        step.innerHTML = `
            <div class="step-num">${idx + 1}</div>
            <div class="step-text">${act}</div>
        `;
        listEl.appendChild(step);
    });
}

function updateClassStats(stats) {
    const totalEl = document.getElementById('statTotalAssessed');
    if (totalEl) totalEl.textContent = stats.totalAssessed;

    const avgEl = document.getElementById('statAverageScore');
    if (avgEl) avgEl.textContent = `${stats.averageScore}%`;

    const passEl = document.getElementById('statPassRate');
    if (passEl) passEl.textContent = `${stats.passRate}%`;

    const riskEl = document.getElementById('statAtRiskCount');
    if (riskEl) riskEl.textContent = stats.atRiskCount;

    const honorEl = document.getElementById('statHonorCount');
    if (honorEl) honorEl.textContent = stats.honorRollCount;
}

/* ==========================================================================
   Quick Sample Profiles Loader
   ========================================================================== */
function initSampleProfiles() {
    const chips = document.querySelectorAll('[data-sample-type]');
    chips.forEach(chip => {
        chip.addEventListener('click', () => {
            const type = chip.getAttribute('data-sample-type');
            fetch(`/Home/Sample?type=${type}`)
                .then(r => r.json())
                .then(data => {
                    if (data.success && data.student) {
                        applyStudentToForm(data.student);
                        updateDashboardWithResult(data.result);
                        showToast(`Loaded Sample: ${data.student.studentName} (${data.result.performanceCategory})`);
                    }
                })
                .catch(err => {
                    console.error('Failed to load sample profile', err);
                });
        });
    });
}

function applyStudentToForm(student) {
    setVal('studentNameInput', student.studentName);
    setVal('studentIdInput', student.studentId);
    setVal('departmentSelect', student.department);
    setVal('semesterSelect', student.semester);

    setSliderPair('attendanceSlider', 'attendanceInput', 'attendanceBadge', student.attendance);
    setSliderPair('marksSlider', 'marksInput', 'marksBadge', student.marks);
    setSliderPair('midtermSlider', 'midtermInput', 'midtermBadge', student.midtermScore);
    setSliderPair('assignmentSlider', 'assignmentInput', 'assignmentBadge', student.assignmentScore);
    setSliderPair('studyHoursSlider', 'studyHoursInput', 'studyHoursBadge', student.studyHoursPerWeek);
    setSliderPair('participationSlider', 'participationInput', 'participationBadge', student.participationScore);

    setVal('previousGpaInput', student.previousGpa);
    checkAttendanceThreshold();
}

function setVal(id, val) {
    const el = document.getElementById(id);
    if (el) el.value = val;
}

function setSliderPair(sliderId, inputId, badgeId, val) {
    setVal(sliderId, val);
    setVal(inputId, val);
    const b = document.getElementById(badgeId);
    if (b) b.textContent = val;
}

/* ==========================================================================
   What-If Target Simulator
   ========================================================================== */
function initWhatIfSimulator() {
    const simExamSlider = document.getElementById('simExamSlider');
    const simExamVal = document.getElementById('simExamVal');
    const simResultScore = document.getElementById('simResultScore');
    const simResultGpa = document.getElementById('simResultGpa');

    if (!simExamSlider) return;

    simExamSlider.addEventListener('input', (e) => {
        const simScore = parseFloat(e.target.value);
        if (simExamVal) simExamVal.textContent = simScore;

        const currentAtt = parseFloat(document.getElementById('attendanceInput')?.value) || 85;
        const currentMid = parseFloat(document.getElementById('midtermInput')?.value) || 75;
        const currentAssign = parseFloat(document.getElementById('assignmentInput')?.value) || 80;
        const currentHours = parseFloat(document.getElementById('studyHoursInput')?.value) || 12;
        const currentPart = parseFloat(document.getElementById('participationInput')?.value) || 80;

        const academic = (simScore * 0.6) + (currentMid * 0.4);
        const practical = currentAssign;
        const consistency = currentAtt;
        const studyScore = Math.min(100.0, (currentHours / 20.0) * 100.0);
        const effort = (studyScore * 0.6) + (currentPart * 0.4);

        const composite = Math.round(((academic * 0.35) + (practical * 0.25) + (consistency * 0.20) + (effort * 0.20)) * 10) / 10;
        const gpa = Math.round(Math.min(4.0, (composite / 100.0) * 4.0) * 100) / 100;

        if (simResultScore) simResultScore.textContent = `${composite}%`;
        if (simResultGpa) simResultGpa.textContent = `${gpa.toFixed(2)} GPA`;
    });
}

/* ==========================================================================
   Cohort Roster Table Search & Filter
   ========================================================================== */
function initRosterFilters() {
    const searchInput = document.getElementById('rosterSearchInput');
    const filterChips = document.querySelectorAll('.filter-chip');

    let currentFilter = 'all';

    filterChips.forEach(chip => {
        chip.addEventListener('click', () => {
            filterChips.forEach(c => c.classList.remove('active'));
            chip.classList.add('active');
            currentFilter = chip.getAttribute('data-filter') || 'all';
            applyRosterFilters();
        });
    });

    if (searchInput) {
        searchInput.addEventListener('input', () => {
            applyRosterFilters();
        });
    }

    function applyRosterFilters() {
        const query = (searchInput?.value || '').toLowerCase().trim();
        const rows = document.querySelectorAll('#rosterTableBody tr');

        rows.forEach(row => {
            const name = (row.getAttribute('data-student-name') || '').toLowerCase();
            const id = (row.getAttribute('data-student-id') || '').toLowerCase();
            const risk = (row.getAttribute('data-risk') || '').toLowerCase();
            const score = parseFloat(row.getAttribute('data-score')) || 0;
            const att = parseFloat(row.getAttribute('data-att')) || 0;

            let matchesQuery = !query || name.includes(query) || id.includes(query);
            let matchesFilter = true;

            if (currentFilter === 'honor') {
                matchesFilter = score >= 80;
            } else if (currentFilter === 'passing') {
                matchesFilter = score >= 50;
            } else if (currentFilter === 'risk') {
                matchesFilter = risk === 'high' || risk === 'critical';
            } else if (currentFilter === 'attendance-alert') {
                matchesFilter = att < 75.0;
            }

            if (matchesQuery && matchesFilter) {
                row.style.display = '';
            } else {
                row.style.display = 'none';
            }
        });
    }

    // Connect Load row buttons
    document.querySelectorAll('.row-load-btn').forEach(btn => {
        btn.addEventListener('click', (e) => {
            const rawData = btn.getAttribute('data-student-json');
            if (rawData) {
                try {
                    const student = JSON.parse(rawData);
                    applyStudentToForm(student);
                    triggerLiveRecalculation();
                    showToast(`Loaded ${student.studentName} into active assessment form`);
                    window.scrollTo({ top: document.getElementById('assessmentSection').offsetTop - 80, behavior: 'smooth' });
                } catch (e) {
                    console.error('Failed to parse student data', e);
                }
            }
        });
    });
}

/* ==========================================================================
   Toast Notification Helper
   ========================================================================== */
function showToast(message) {
    let toast = document.getElementById('appToast');
    if (!toast) {
        toast = document.createElement('div');
        toast.id = 'appToast';
        toast.className = 'toast-notice';
        document.body.appendChild(toast);
    }

    toast.innerHTML = `
        <svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="#6366f1" stroke-width="2.5"><polyline points="20 6 9 17 4 12"/></svg>
        <span>${message}</span>
    `;

    toast.classList.add('show');
    clearTimeout(toast._timeout);
    toast._timeout = setTimeout(() => {
        toast.classList.remove('show');
    }, 3200);
}

/* ==========================================================================
   Feature 1: Interactive Target GPA Reverse Solver
   ========================================================================== */
function initTargetGpaSolver() {
    const slider = document.getElementById('targetGpaSlider');
    const displayVal = document.getElementById('targetGpaDisplayVal');
    const solveBtn = document.getElementById('btnSolveTargetGpa');

    if (!slider) return;

    slider.addEventListener('input', (e) => {
        if (displayVal) displayVal.textContent = parseFloat(e.target.value).toFixed(2);
        calculateTargetGpa();
    });

    if (solveBtn) {
        solveBtn.addEventListener('click', calculateTargetGpa);
    }

    // Trigger initial calculation
    calculateTargetGpa();
}

function calculateTargetGpa() {
    const slider = document.getElementById('targetGpaSlider');
    if (!slider) return;

    const targetGpa = parseFloat(slider.value) || 3.5;
    const att = parseFloat(document.getElementById('attendanceInput')?.value) || 80;
    const mid = parseFloat(document.getElementById('midtermInput')?.value) || 75;
    const assign = parseFloat(document.getElementById('assignmentInput')?.value) || 80;
    const part = parseFloat(document.getElementById('participationInput')?.value) || 75;

    fetch('/Home/SolveTargetGpa', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({
            targetGpa: targetGpa,
            currentAttendance: att,
            currentMidterm: mid,
            currentAssignment: assign,
            currentParticipation: part
        })
    })
    .then(r => r.json())
    .then(data => {
        if (data.success && data.solution) {
            const sol = data.solution;
            const marksEl = document.getElementById('solverRequiredMarks');
            const hoursEl = document.getElementById('solverStudyHours');
            const adviceEl = document.getElementById('solverAdviceText');

            if (marksEl) marksEl.textContent = `${sol.requiredExamMarks}%`;
            if (hoursEl) hoursEl.textContent = `${sol.recommendedStudyHoursPerWeek} hrs/wk`;
            if (adviceEl) {
                let badgeColor = sol.feasibility.includes('Achievable') ? 'var(--success)' : sol.feasibility.includes('Challenging') ? 'var(--warning)' : 'var(--danger)';
                adviceEl.innerHTML = `<span style="font-weight:700; color:${badgeColor};">[${sol.feasibility}]</span> ${sol.advice}`;
            }
        }
    })
    .catch(err => console.error('Target GPA solver error:', err));
}

/* ==========================================================================
   Feature 2: AI Study Plan & Remediation Roadmap Modal
   ========================================================================== */
function initStudyPlanModal() {
    const modal = document.getElementById('studyPlanModal');
    const openBtn = document.getElementById('btnOpenStudyPlanModal');
    const closeIcon = document.getElementById('btnCloseStudyPlanModal');
    const closeBtn = document.getElementById('btnCloseStudyPlanBtn');
    const body = document.getElementById('studyPlanModalBody');
    const subtitle = document.getElementById('studyPlanStudentSubtitle');

    if (!modal || !openBtn) return;

    const closeModal = () => { modal.style.display = 'none'; };
    if (closeIcon) closeIcon.addEventListener('click', closeModal);
    if (closeBtn) closeBtn.addEventListener('click', closeModal);

    modal.addEventListener('click', (e) => {
        if (e.target === modal) closeModal();
    });

    openBtn.addEventListener('click', () => {
        const student = collectFormData();
        modal.style.display = 'flex';

        if (subtitle) {
            subtitle.textContent = `Personalized Roadmap for ${student.studentName || 'Student'} (${student.department || 'Course'})`;
        }

        body.innerHTML = `
            <div style="text-align:center; padding:2rem; color:var(--text-muted);">
                <div class="spinner-border" style="display:inline-block; width:2.2rem; height:2.2rem; border:3px solid var(--border-subtle); border-top-color:var(--accent-primary); border-radius:50%; animation:spin 1s linear infinite;"></div>
                <p style="margin-top:0.75rem; font-weight:600; color:var(--text-secondary);">Synthesizing high-yield 4-week remediation milestones...</p>
            </div>
        `;

        fetch('/Home/GenerateStudyPlan', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(student)
        })
        .then(r => r.json())
        .then(data => {
            if (data.success && data.plan) {
                renderStudyPlan(data.plan, data.result);
            } else {
                body.innerHTML = `<div style="color:var(--danger); padding:1rem;">Failed to generate study plan.</div>`;
            }
        })
        .catch(err => {
            console.error(err);
            body.innerHTML = `<div style="color:var(--danger); padding:1rem;">Error connecting to study advisor engine.</div>`;
        });
    });
}

function renderStudyPlan(plan, result) {
    const body = document.getElementById('studyPlanModalBody');
    if (!body) return;

    let html = `
        <div style="background:rgba(99,102,241,0.08); border:1px solid var(--border-glow); border-radius:var(--radius-md); padding:1rem 1.25rem; margin-bottom:1.25rem;">
            <div style="display:flex; justify-content:space-between; align-items:center; flex-wrap:wrap; gap:8px;">
                <div>
                    <span style="font-size:0.75rem; text-transform:uppercase; color:var(--text-muted); font-weight:700;">Strategic Focus</span>
                    <h4 style="font-size:1.05rem; color:var(--text-primary); margin-top:2px; font-weight:700;">${plan.primaryFocus}</h4>
                </div>
                <div style="text-align:right;">
                    <span style="font-size:0.75rem; text-transform:uppercase; color:var(--text-muted); font-weight:700;">Target Weekly Rigor</span>
                    <div style="font-size:1.15rem; font-family:var(--font-mono); color:var(--success); font-weight:700;">${plan.weeklyRecommendedHours} hrs/week</div>
                </div>
            </div>
        </div>

        <h4 style="font-size:0.9rem; font-weight:700; text-transform:uppercase; letter-spacing:0.05em; color:var(--text-muted); margin-bottom:0.75rem;">
            Weekly Milestone Blueprint
        </h4>
    `;

    plan.milestones.forEach(m => {
        html += `
            <div class="plan-week-card">
                <div style="display:flex; justify-content:space-between; align-items:center; margin-bottom:0.4rem;">
                    <div style="display:flex; align-items:center; gap:8px;">
                        <span class="plan-week-badge">Week ${m.weekNumber}</span>
                        <strong style="font-size:0.92rem; color:var(--text-primary);">${m.title}</strong>
                    </div>
                    <span style="font-family:var(--font-mono); font-size:0.8rem; color:var(--accent-primary); font-weight:600;">${m.recommendedHours} hrs</span>
                </div>

                <div style="font-size:0.8rem; color:var(--text-secondary); margin-bottom:0.4rem;">
                    <strong>Focus:</strong> ${m.focusArea}
                </div>

                <div class="plan-technique-tag">
                    <span>💡 Technique:</span> ${m.highYieldTechnique}
                </div>

                <ul class="plan-action-list">
                    ${m.actionItems.map(item => `<li>${item}</li>`).join('')}
                </ul>
            </div>
        `;
    });

    if (plan.diagnosticTips && plan.diagnosticTips.length > 0) {
        html += `
            <div style="margin-top:1.25rem; padding:1rem; border-radius:var(--radius-md); background:rgba(255,255,255,0.02); border:1px solid var(--border-subtle);">
                <strong style="font-size:0.85rem; color:var(--accent-primary); display:block; margin-bottom:6px;">🧠 Evidence-Based Learning Principles:</strong>
                <ul style="padding-left:1.25rem; font-size:0.8rem; color:var(--text-secondary); line-height:1.5;">
                    ${plan.diagnosticTips.map(tip => `<li>${tip}</li>`).join('')}
                </ul>
            </div>
        `;
    }

    body.innerHTML = html;
}

/* ==========================================================================
   Feature 3: Batch CSV Student Roster Upload
   ========================================================================== */
function initBatchUpload() {
    const modal = document.getElementById('batchUploadModal');
    const openBtn = document.getElementById('btnOpenBatchModal');
    const closeIcon = document.getElementById('btnCloseBatchModal');
    const cancelBtn = document.getElementById('btnCancelBatchModal');
    const submitBtn = document.getElementById('btnSubmitBatchUpload');
    const sampleBtn = document.getElementById('btnLoadSampleCsv');
    const fileInput = document.getElementById('batchCsvFileInput');
    const textarea = document.getElementById('batchCsvTextarea');
    const resultBox = document.getElementById('batchProgressResult');

    if (!modal || !openBtn) return;

    const closeModal = () => { modal.style.display = 'none'; };
    if (closeIcon) closeIcon.addEventListener('click', closeModal);
    if (cancelBtn) cancelBtn.addEventListener('click', closeModal);

    modal.addEventListener('click', (e) => {
        if (e.target === modal) closeModal();
    });

    openBtn.addEventListener('click', () => {
        modal.style.display = 'flex';
        if (resultBox) resultBox.style.display = 'none';
    });

    if (sampleBtn && textarea) {
        sampleBtn.addEventListener('click', () => {
            textarea.value = [
                'StudentName,StudentId,Department,Semester,Attendance,Marks,Midterm,Assignment,StudyHours,PriorGpa,Participation',
                'Kavya Rao,STU-2024-201,Computer Science & Engineering,Semester 4,94,91,89,95,18,9.2,90',
                'Devan Patel,STU-2024-202,Information Technology,Semester 6,71,58,62,65,7,6.4,60',
                'Zoya Khan,STU-2024-203,Data Science & AI,Semester 4,88,84,80,86,14,8.5,82',
                'Rohan Verma,STU-2024-204,Mechanical Engineering,Semester 4,64,44,48,50,5,5.2,50',
                'Ananya Sen,STU-2024-205,Electronics & Communication,Semester 6,96,95,93,98,20,9.7,95'
            ].join('\n');
            showToast('Sample cohort roster populated');
        });
    }

    if (fileInput && textarea) {
        fileInput.addEventListener('change', (e) => {
            const file = e.target.files[0];
            if (!file) return;

            const reader = new FileReader();
            reader.onload = (evt) => {
                textarea.value = evt.target.result;
                showToast(`Loaded ${file.name}`);
            };
            reader.readAsText(file);
        });
    }

    if (submitBtn && textarea) {
        submitBtn.addEventListener('click', () => {
            const text = textarea.value.trim();
            if (!text) {
                alert('Please enter or upload CSV data first.');
                return;
            }

            submitBtn.disabled = true;
            submitBtn.innerHTML = '<span>Processing Roster...</span>';

            fetch('/Home/BatchUploadCsv', {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify({ csvContent: text })
            })
            .then(r => r.json())
            .then(data => {
                submitBtn.disabled = false;
                submitBtn.innerHTML = '<span>Evaluate & Import Cohort</span>';

                if (data.success && data.batchResult) {
                    const res = data.batchResult;
                    if (resultBox) {
                        resultBox.style.display = 'block';
                        resultBox.innerHTML = `
                            <div style="font-weight:700; color:var(--success); margin-bottom:4px;">
                                ✓ Successfully evaluated and imported ${res.successfulCount} students!
                            </div>
                            <div style="font-size:0.8rem; color:var(--text-secondary);">
                                Identified <strong style="color:var(--danger)">${res.highRiskCount}</strong> at-risk profiles and 
                                <strong style="color:var(--warning)">${res.debarredAttendanceCount}</strong> attendance alerts (&lt;75%).
                            </div>
                            <button type="button" class="btn btn-primary btn-sm" style="margin-top:0.75rem;" onclick="window.location.reload()">
                                Reload Dashboard with Updated Records
                            </button>
                        `;
                    }
                    showToast(`Processed ${res.successfulCount} students`);
                } else {
                    alert('Error importing batch: ' + (data.message || 'Unknown error'));
                }
            })
            .catch(err => {
                submitBtn.disabled = false;
                submitBtn.innerHTML = '<span>Evaluate & Import Cohort</span>';
                console.error(err);
                alert('Failed to connect to batch upload endpoint.');
            });
        });
    }
}

/* ==========================================================================
   Feature 4: Cohort Intelligence, Bar Charts & Line Graph Visualizations
   ========================================================================== */
let deptComparisonChart = null;
let cohortTrendLineChart = null;
let riskDistributionBarChart = null;
let gradeDistributionChart = null;

function initCohortAnalytics() {
    const refreshBtn = document.getElementById('btnRefreshAnalytics');
    if (refreshBtn) {
        refreshBtn.addEventListener('click', () => {
            loadCohortAnalytics();
            showToast('Cohort analytics refreshed');
        });
    }

    loadCohortAnalytics();
}

function loadCohortAnalytics() {
    fetch('/Home/GetCohortAnalytics')
        .then(r => r.json())
        .then(data => {
            if (data.success && data.analytics) {
                renderCohortCharts(data.analytics);
            }
        })
        .catch(err => console.error('Error fetching cohort analytics:', err));
}

function renderCohortCharts(analytics) {
    if (typeof Chart === 'undefined') return;

    const isDark = document.documentElement.getAttribute('data-theme') !== 'light';
    const textColor = isDark ? '#94a3b8' : '#475569';
    const gridColor = isDark ? 'rgba(255, 255, 255, 0.08)' : 'rgba(0, 0, 0, 0.07)';

    // 1. Department Breakdown Bar Chart
    const deptCanvas = document.getElementById('deptComparisonChart');
    if (deptCanvas && analytics.departmentBreakdown) {
        const labels = analytics.departmentBreakdown.map(d => d.department.length > 18 ? d.department.substring(0, 16) + '...' : d.department);
        const avgScores = analytics.departmentBreakdown.map(d => d.averageScore);
        const avgAtt = analytics.departmentBreakdown.map(d => d.averageAttendance);

        if (deptComparisonChart) deptComparisonChart.destroy();

        deptComparisonChart = new Chart(deptCanvas, {
            type: 'bar',
            data: {
                labels: labels,
                datasets: [
                    {
                        label: 'Mean Composite Score (%)',
                        data: avgScores,
                        backgroundColor: 'rgba(99, 102, 241, 0.8)',
                        borderRadius: 6
                    },
                    {
                        label: 'Avg Attendance (%)',
                        data: avgAtt,
                        backgroundColor: 'rgba(16, 185, 129, 0.75)',
                        borderRadius: 6
                    }
                ]
            },
            options: {
                responsive: true,
                maintainAspectRatio: false,
                plugins: {
                    legend: {
                        labels: { color: textColor, font: { family: 'Plus Jakarta Sans', size: 11 } }
                    }
                },
                scales: {
                    x: {
                        ticks: { color: textColor, font: { family: 'Plus Jakarta Sans', size: 10 } },
                        grid: { display: false }
                    },
                    y: {
                        min: 0,
                        max: 100,
                        ticks: { color: textColor, font: { family: 'JetBrains Mono', size: 10 } },
                        grid: { color: gridColor }
                    }
                }
            }
        });
    }

    // 2. Cohort Composite & Passing Trend Line Graph
    const trendCanvas = document.getElementById('cohortTrendLineChart');
    if (trendCanvas && analytics.scoreTrends) {
        const trendLabels = analytics.scoreTrends.map(t => t.studentName.split(' ')[0]);
        const compositeSeries = analytics.scoreTrends.map(t => t.compositeScore);
        const passProbSeries = analytics.scoreTrends.map(t => t.passingProbability);

        if (cohortTrendLineChart) cohortTrendLineChart.destroy();

        cohortTrendLineChart = new Chart(trendCanvas, {
            type: 'line',
            data: {
                labels: trendLabels,
                datasets: [
                    {
                        label: 'Composite Score (%)',
                        data: compositeSeries,
                        borderColor: '#6366f1',
                        backgroundColor: 'rgba(99, 102, 241, 0.16)',
                        fill: true,
                        tension: 0.35,
                        pointRadius: 4,
                        pointBackgroundColor: '#6366f1',
                        borderWidth: 2.5
                    },
                    {
                        label: 'Passing Prob (%)',
                        data: passProbSeries,
                        borderColor: '#10b981',
                        backgroundColor: 'rgba(16, 185, 129, 0.08)',
                        fill: false,
                        borderDash: [5, 4],
                        tension: 0.35,
                        pointRadius: 3.5,
                        pointBackgroundColor: '#10b981',
                        borderWidth: 2
                    }
                ]
            },
            options: {
                responsive: true,
                maintainAspectRatio: false,
                plugins: {
                    legend: {
                        labels: { color: textColor, font: { family: 'Plus Jakarta Sans', size: 11 } }
                    }
                },
                scales: {
                    x: {
                        ticks: { color: textColor, font: { family: 'Plus Jakarta Sans', size: 10 } },
                        grid: { display: false }
                    },
                    y: {
                        min: 0,
                        max: 100,
                        ticks: { color: textColor, font: { family: 'JetBrains Mono', size: 10 } },
                        grid: { color: gridColor }
                    }
                }
            }
        });
    }

    // 3. Risk Tier Breakdown Bar Chart
    const riskCanvas = document.getElementById('riskDistributionBarChart');
    if (riskCanvas && analytics.riskDistribution) {
        const riskLabels = Object.keys(analytics.riskDistribution);
        const riskCounts = Object.values(analytics.riskDistribution);

        if (riskDistributionBarChart) riskDistributionBarChart.destroy();

        riskDistributionBarChart = new Chart(riskCanvas, {
            type: 'bar',
            data: {
                labels: riskLabels,
                datasets: [{
                    label: 'Students in Tier',
                    data: riskCounts,
                    backgroundColor: [
                        'rgba(16, 185, 129, 0.85)', // Low
                        'rgba(245, 158, 11, 0.85)', // Moderate
                        'rgba(249, 115, 22, 0.85)', // High
                        'rgba(239, 68, 68, 0.85)'   // Critical
                    ],
                    borderRadius: 6
                }]
            },
            options: {
                responsive: true,
                maintainAspectRatio: false,
                plugins: {
                    legend: { display: false }
                },
                scales: {
                    x: {
                        ticks: { color: textColor, font: { family: 'Plus Jakarta Sans', size: 11, weight: '600' } },
                        grid: { display: false }
                    },
                    y: {
                        beginAtZero: true,
                        ticks: { stepSize: 1, color: textColor, font: { family: 'JetBrains Mono', size: 10 } },
                        grid: { color: gridColor }
                    }
                }
            }
        });
    }

    // 4. Letter Grade Distribution Doughnut Chart
    const gradeCanvas = document.getElementById('gradeDistributionChart');
    if (gradeCanvas && analytics.gradeDistribution) {
        const gradeLabels = Object.keys(analytics.gradeDistribution);
        const gradeCounts = Object.values(analytics.gradeDistribution);

        if (gradeDistributionChart) gradeDistributionChart.destroy();

        gradeDistributionChart = new Chart(gradeCanvas, {
            type: 'doughnut',
            data: {
                labels: gradeLabels,
                datasets: [{
                    data: gradeCounts,
                    backgroundColor: [
                        '#8b5cf6', // A+
                        '#3b82f6', // A
                        '#0ea5e9', // B
                        '#f59e0b', // C
                        '#f97316', // D
                        '#ef4444'  // F
                    ],
                    borderWidth: 2,
                    borderColor: isDark ? '#141c2e' : '#ffffff'
                }]
            },
            options: {
                responsive: true,
                maintainAspectRatio: false,
                plugins: {
                    legend: {
                        position: 'right',
                        labels: { color: textColor, font: { family: 'Plus Jakarta Sans', size: 11 } }
                    }
                },
                cutout: '65%'
            }
        });
    }
}

/* ==========================================================================
   Feature 5: Create New Student Workflow & Live Roster Sync
   ========================================================================== */
function initCreateStudentWorkflow() {
    const btnNew = document.getElementById('btnNewStudentMode');
    const btnRosterNew = document.getElementById('btnRosterCreateStudent');
    const btnExit = document.getElementById('btnExitCreateMode');
    const btnSave = document.getElementById('btnCreateSaveStudent');
    const banner = document.getElementById('createModeBanner');

    const enterCreateMode = () => {
        const randId = Math.floor(100 + Math.random() * 899);
        setVal('studentNameInput', '');
        setVal('studentIdInput', `STU-2026-${randId}`);
        setSliderPair('attendanceSlider', 'attendanceInput', 'attendanceBadge', 85);
        setSliderPair('marksSlider', 'marksInput', 'marksBadge', 78);
        setSliderPair('midtermSlider', 'midtermInput', 'midtermBadge', 75);
        setSliderPair('assignmentSlider', 'assignmentInput', 'assignmentBadge', 82);
        setSliderPair('studyHoursSlider', 'studyHoursInput', 'studyHoursBadge', 14);
        setSliderPair('participationSlider', 'participationInput', 'participationBadge', 80);
        setVal('previousGpaInput', 8.0);
        checkAttendanceThreshold();

        if (banner) banner.classList.add('active');
        const section = document.getElementById('assessmentSection');
        if (section) window.scrollTo({ top: section.offsetTop - 80, behavior: 'smooth' });
        const nameInput = document.getElementById('studentNameInput');
        if (nameInput) setTimeout(() => nameInput.focus(), 250);
        showToast('Ready to create new student profile');
    };

    if (btnNew) btnNew.addEventListener('click', enterCreateMode);
    if (btnRosterNew) btnRosterNew.addEventListener('click', enterCreateMode);
    if (btnExit && banner) {
        btnExit.addEventListener('click', () => {
            banner.classList.remove('active');
        });
    }

    if (btnSave) {
        btnSave.addEventListener('click', () => {
            const payload = collectFormData();
            const rawName = document.getElementById('studentNameInput')?.value?.trim();
            if (!rawName || rawName.length < 2) {
                showToast('Please enter a valid Student Full Name (min 2 characters)');
                document.getElementById('studentNameInput')?.focus();
                return;
            }
            payload.studentName = rawName;

            btnSave.disabled = true;
            btnSave.innerHTML = '<span>Saving...</span>';

            fetch('/Home/CreateStudent', {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify(payload)
            })
            .then(r => r.json())
            .then(data => {
                btnSave.disabled = false;
                btnSave.innerHTML = `
                    <svg width="17" height="17" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2"><path d="M16 21v-2a4 4 0 0 0-4-4H5a4 4 0 0 0-4 4v2"/><circle cx="9" cy="7" r="4"/><line x1="20" y1="8" x2="20" y2="14"/><line x1="23" y1="11" x2="17" y2="11"/></svg>
                    <span>Create &amp; Save to Cohort</span>
                `;

                if (data.success) {
                    if (banner) banner.classList.remove('active');
                    if (data.result) updateDashboardWithResult(data.result);
                    if (data.classStats) updateClassStats(data.classStats);
                    if (data.analytics) renderCohortCharts(data.analytics);
                    if (data.recentAssessments) renderRosterTable(data.recentAssessments);
                    showToast(data.message || `Created record for ${payload.studentName}`);
                } else {
                    showToast(data.message || 'Could not create student record');
                }
            })
            .catch(err => {
                btnSave.disabled = false;
                btnSave.innerHTML = `
                    <svg width="17" height="17" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2"><path d="M16 21v-2a4 4 0 0 0-4-4H5a4 4 0 0 0-4 4v2"/><circle cx="9" cy="7" r="4"/><line x1="20" y1="8" x2="20" y2="14"/><line x1="23" y1="11" x2="17" y2="11"/></svg>
                    <span>Create &amp; Save to Cohort</span>
                `;
                console.error('Create student error:', err);
                showToast('Error saving student record');
            });
        });
    }
}

function escapeHtml(str) {
    return String(str ?? '')
        .replace(/&/g, '&amp;')
        .replace(/</g, '&lt;')
        .replace(/>/g, '&gt;')
        .replace(/"/g, '&quot;')
        .replace(/'/g, '&#39;');
}

function renderRosterTable(records) {
    const tbody = document.getElementById('rosterTableBody');
    if (!tbody || !Array.isArray(records)) return;

    tbody.innerHTML = '';
    records.forEach(r => {
        const stu = r.student;
        const res = r.result;
        const gradeClass = (res.gradeLetter || 'B').replace('+', '-plus');
        const riskTheme = res.dropoutRisk === 'Low' ? 'success' : res.dropoutRisk === 'Moderate' ? 'warning' : 'danger';
        const attColor = stu.attendance < 75 ? '--danger' : '--text-secondary';

        const tr = document.createElement('tr');
        tr.setAttribute('data-student-name', stu.studentName);
        tr.setAttribute('data-student-id', stu.studentId);
        tr.setAttribute('data-risk', res.dropoutRisk);
        tr.setAttribute('data-score', res.compositeScore);
        tr.setAttribute('data-att', stu.attendance);

        tr.innerHTML = `
            <td>
                <div class="student-meta-cell">
                    <span class="student-name-strong">${escapeHtml(stu.studentName)}</span>
                    <span class="student-id-sub">${escapeHtml(stu.studentId)} &bull; ${escapeHtml(stu.semester)}</span>
                </div>
            </td>
            <td>${escapeHtml(stu.department)}</td>
            <td><span style="font-weight:600; color:var(${attColor});">${stu.attendance}%</span></td>
            <td>${stu.marks}%</td>
            <td>${stu.midtermScore}%</td>
            <td>${stu.assignmentScore}%</td>
            <td><strong style="font-family:var(--font-mono); color:var(--text-primary);">${res.compositeScore}%</strong></td>
            <td><span class="badge-tag grade-${gradeClass}">${escapeHtml(res.gradeLetter)}</span></td>
            <td style="font-family:var(--font-mono);">${Number(res.projectedGpa4).toFixed(2)}</td>
            <td><span class="badge-tag" style="background:var(--${riskTheme}-bg); color:var(--${riskTheme});">${escapeHtml(res.dropoutRisk)}</span></td>
            <td>
                ${res.isEligibleForExam
                    ? '<span style="color:var(--success); font-size:0.8rem; font-weight:600;">✓ Eligible</span>'
                    : '<span style="color:var(--danger); font-size:0.8rem; font-weight:700;">⚠ Debarred (&lt;75%)</span>'}
            </td>
            <td style="white-space: nowrap;">
                <button type="button" class="row-action-btn row-load-btn" title="Load student into diagnostic form">Load</button>
                <a href="/Home/GradeCard?id=${encodeURIComponent(r.id)}" target="_blank" class="row-action-btn" style="text-decoration:none; display:inline-block; margin-left:4px; color:var(--accent-primary); border-color:var(--border-glow);" title="View & Print Official Grade Card (PDF)">Report</a>
            </td>
        `;

        const loadBtn = tr.querySelector('.row-load-btn');
        if (loadBtn) {
            loadBtn.addEventListener('click', () => {
                applyStudentToForm(stu);
                triggerLiveRecalculation();
                showToast(`Loaded ${stu.studentName} into active assessment form`);
                window.scrollTo({ top: document.getElementById('assessmentSection').offsetTop - 80, behavior: 'smooth' });
            });
        }

        tbody.appendChild(tr);
    });
}

