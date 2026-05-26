class LessonManager {
    constructor(lessonId, totalSlides) {
        this.lessonId = lessonId;
        this.totalSlides = totalSlides;
        this.selectedAnswer = null;
        this.currentSlidePosition = 1;
        this.score = 0;
        this.isCorrect = false;
        console.log(this.lessonId + this.totalSlides + this.selectedAnswer + this.currentSlidePosition);
        this.initializeSlide();
        this.setupEventListeners();
        this.setupExitWarning();
    }

    initializeSlide() {
        const slideWrapper = document.querySelector('.slide-wrapper');
        this.currentSlideId = slideWrapper.dataset.slideId;
        this.currentSlidePosition = parseInt(slideWrapper.dataset.slidePosition) || 1;

        // Reset UI state
        this.selectedAnswer = null;
        this.isCorrect = false;
        document.getElementById('submitBtn').disabled = true;
        document.getElementById('feedback').classList.add('d-none');
        document.getElementById('nextBtn').classList.add('d-none');
        document.getElementById('finishBtn').classList.add('d-none');
        document.getElementById('submitBtn').classList.remove('d-none');
    }

    setupEventListeners() {
        // Exit lesson
        document.getElementById('confirm-exit')?.addEventListener('click', () => {
            window.location.href = '/Dashboard';
        });

        // Setup exit warning
        window.addEventListener('beforeunload', (e) => {
            e.preventDefault();
            e.returnValue = 'Your progress will be lost if you leave this page.';
        });
    }

    setupExitWarning() {
        // Add exit button to navigation if needed
        const exitBtn = document.createElement('button');
        exitBtn.className = 'btn btn-outline-danger btn-sm';
        exitBtn.innerHTML = '<i class="fas fa-sign-out-alt me-1"></i> Exit';
        exitBtn.onclick = () => {
            const modal = new bootstrap.Modal(document.getElementById('exit-modal'));
            modal.show();
        };

        // Add to navigation area if exists
        const navArea = document.querySelector('.card-header');
        if (navArea) {
            navArea.appendChild(exitBtn);
        }
    }

    async submitAnswer() {
        console.log("hello submit" + this.lessonId);
        if (!this.selectedAnswer) return;

        // Disable submit button and show loading
        const submitBtn = document.getElementById('submitBtn');
        submitBtn.disabled = true;
        submitBtn.innerHTML = '<i class="fas fa-spinner fa-spin me-2"></i>Submitting...';

        try {
            console.log("hello submit" + this.lessonId + "poisi" + this.currentSlidePosition + this.selectedAnswer);

            const submitAnswerData = {
                lessonId: this.lessonId,
                slidePosition: this.currentSlidePosition,
                answer: this.selectedAnswer
            };
            const response = await fetch('/SubmitSlide', {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json',
                //    'RequestVerificationToken': document.querySelector('input[name="__RequestVerificationToken"]')?.value
                },
                body: JSON.stringify(submitAnswerData)
            });

            const result = await response.json();
            console.log(response);
            if (response.ok) {
                this.handleSubmissionResult(result);
            } else {
                this.showError('Failed to submit answer. Please try again.');
            }
        } catch (error) {
            console.log('Error submitting answer:', error);
            this.showError('An error occurred. Please try again.');
        } finally {
            submitBtn.innerHTML = 'Submit Answer';
        }
    }

    handleSubmissionResult(result) {
        this.isCorrect = true;

        // Disable all answer options
        document.querySelectorAll('.answer-option').forEach(opt => {
            opt.onclick = null;
            opt.style.cursor = 'default';
        });

        // Mark selected answer
        const selectedElement = document.querySelector('.answer-option.selected');
        if (selectedElement) {
            selectedElement.classList.add(this.isCorrect ? 'correct' : 'incorrect');
        }

        // Show feedback
        this.showFeedback(result);

        // Update score if correct
        if (this.isCorrect) {
            this.score += 2; // 2 points per correct answer
            this.updateScore();
        }

        // Update progress
        this.updateProgress();

        // Switch buttons
        document.getElementById('submitBtn').classList.add('d-none');

        if (this.currentSlidePosition >= this.totalSlides) {
            document.getElementById('finishBtn').classList.remove('d-none');
        } else {
            document.getElementById('nextBtn').classList.remove('d-none');
        }
    }

    showFeedback(result) {
        const feedback = document.getElementById('feedback');
        feedback.classList.remove('d-none');

        if (this.isCorrect) {
            feedback.querySelector('.feedback-correct').classList.remove('d-none');
            feedback.querySelector('.feedback-incorrect').classList.add('d-none');

            // Set correct feedback message
            const correctFeedback = document.getElementById('correct-feedback');
            correctFeedback.textContent = result.feedback || 'Well done!';
        } else {
            feedback.querySelector('.feedback-correct').classList.add('d-none');
            feedback.querySelector('.feedback-incorrect').classList.remove('d-none');

            // Set incorrect feedback message
            const incorrectFeedback = document.getElementById('incorrect-feedback');
            incorrectFeedback.textContent = result.feedback || 'Try again or check the explanation.';
        }
    }

    //showError(message) {
    //    // Create error alert
    //    const errorAlert = document.createElement('div');
    //    errorAlert.className = 'alert alert-danger alert-dismissible fade show';
    //    errorAlert.innerHTML = `
    //        <i class="fas fa-exclamation-triangle me-2"></i>
    //        ${message}
    //        <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
    //    `;

    //    // Insert before question card
    //    const questionCard = document.querySelector('.question-card');
    //    questionCard.parentNode.insertBefore(errorAlert, questionCard);

    //    // Re-enable submit button
    //    document.getElementById('submitBtn').disabled = false;
    //}

    updateScore() {
        const scoreElement = document.getElementById('current-score');
        scoreElement.textContent = `${this.score} points`;
    }

    updateProgress() {
        const completedSlides = this.currentSlidePosition;
        const progressText = document.getElementById('progress-text');
        const progressBar = document.getElementById('progress-bar');

        progressText.textContent = `${completedSlides}/${this.totalSlides}`;

        const progressPercentage = (completedSlides / this.totalSlides) * 100;
        progressBar.style.width = `${progressPercentage}%`;
    }

    async nextQuestion() {
        try {
            const response = await fetch(`/Lesson/NextSlide?lessonId=${this.lessonId}`);
            const html = await response.text();

            if (html.includes('lessonCompleted')) {
                // Lesson completed
                window.location.href = `/Lesson/CompletedLesson/${this.lessonId}`;
                return;
            }

            // Replace slide content
            document.getElementById('slide-container').innerHTML = html;

            // Reinitialize for new slide
            this.initializeSlide();

        } catch (error) {
            console.error('Error loading next slide:', error);
            this.showError('Failed to load next question. Please try again.');
        }
    }

    finishLesson() {
        // Remove exit warning
        window.removeEventListener('beforeunload', this.exitWarning);

        // Redirect to lesson completion
        window.location.href = `/Lesson/CompletedLesson/${this.lessonId}`;
    }
}

// Global functions for onclick handlers
function selectAnswer(element, answer) {
    console.log("select answer");

    // Remove selection from all options
    document.querySelectorAll('.answer-option').forEach(opt => {
        opt.classList.remove('selected');
    });

    // Select clicked option
    element.classList.add('selected');

    // Store selected answer
    if (window.lessonManager) {
        window.lessonManager.selectedAnswer = answer;
    }
    console.log(this.selectedAnswer);
    // Enable submit button
    document.getElementById('submitBtn').disabled = false;
}

function submitAnswer() {
    if (window.lessonManager) {
        window.lessonManager.submitAnswer();
    }
}

function nextQuestion() {
    if (window.lessonManager) {
        window.lessonManager.nextQuestion();
    }
}

function finishLesson() {
    if (window.lessonManager) {
        window.lessonManager.finishLesson();
    }
}

// Initialize lesson manager when DOM is ready
document.addEventListener('DOMContentLoaded', function () {
    // This will be set by the view
    if (typeof lessonManager !== 'undefined') {
        window.lessonManager = lessonManager;
    }
});