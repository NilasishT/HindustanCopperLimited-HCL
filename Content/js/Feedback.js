
(function () {
    "use strict";
    document.addEventListener("DOMContentLoaded", function () {
        const form = document.getElementById("feedbackForm");
        if (!form) return;
        // Detect page language from the HTML lang attribute
        const pageLanguage = (document.documentElement.lang || "en").toLowerCase();
        const isHindi = pageLanguage.indexOf("hi") === 0;
        // =========================================
        // Validation Messages
        // =========================================
        const messages = {
            firstName: isHindi
                ? "कृपया अपना पहला नाम दर्ज करें।"
                : "Please enter your first name.",
            lastName: isHindi
                ? "कृपया अपना अंतिम नाम दर्ज करें।"
                : "Please enter your last name.",
            emailRequired: isHindi
                ? "कृपया अपना ईमेल पता दर्ज करें।"
                : "Please enter your email address.",
            emailInvalid: isHindi
                ? "कृपया एक मान्य ईमेल पता दर्ज करें।"
                : "Please enter a valid email address.",
            phoneInvalid: isHindi
                ? "टेलीफ़ोन नंबर में ठीक 11 अंक होने चाहिए।"
                : "Phone number must contain exactly 11 digits.",
            pinInvalid: isHindi
                ? "पिन कोड में ठीक 6 अंक होने चाहिए।"
                : "PIN code must contain exactly 6 digits.",
            address: isHindi
                ? "कृपया अपना पता दर्ज करें।"
                : "Please enter your address.",
            city: isHindi
                ? "कृपया अपने शहर का नाम दर्ज करें।"
                : "Please enter your city.",
            state: isHindi
                ? "कृपया अपने राज्य का नाम दर्ज करें।"
                : "Please enter your state.",
            country: isHindi
                ? "कृपया अपने देश का नाम दर्ज करें।"
                : "Please enter your country.",
            comment: isHindi
                ? "कृपया अपनी टिप्पणी दर्ज करें।"
                : "Please enter your comments.",
            captcha: isHindi
                ? "कृपया सुरक्षा प्रश्न का उत्तर दर्ज करें।"
                : "Please enter the answer to the security question.",
            confirm: isHindi
                ? "क्या आप सुनिश्चित हैं?"
                : "Are you sure?"
        };

        // =========================================
        // Feedback Form Validation Configuration
        // =========================================

        const fields = [
            {
                id: "strf_name",
                errorId: "errmsg",
                required: true,
                message: messages.firstName,
                maxLength: 30
            },
            {
                id: "strm_name",
                errorId: "errmsg1",
                required: false,
                maxLength: 30
            },
            {
                id: "strl_name",
                errorId: "errmsg2",
                required: true,
                message: messages.lastName,
                maxLength: 30
            },
            {
                id: "str_email",
                errorId: "errmsg3",
                required: true,
                message: messages.emailRequired,
                maxLength: 254,
                validate: function (value) {
                    return /^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(value);
                },
                invalidMessage: messages.emailInvalid
            },
            {
                id: "str_ph",
                errorId: "errmsg4",
                required: false,
                maxLength: 11,
                digitsOnly: true,
                validate: function (value) {
                    return /^\d{11}$/.test(value);
                },
                invalidMessage: messages.phoneInvalid
            },
            {
                id: "str_zipcode",
                errorId: "errmsg5",
                required: false,
                maxLength: 6,
                digitsOnly: true,
                validate: function (value) {
                    return /^\d{6}$/.test(value);
                },
                invalidMessage: messages.pinInvalid
            },
            {
                id: "str_address",
                errorId: "errmsg6",
                required: true,
                message: messages.address,
                maxLength: 100
            },
            {
                id: "str_city",
                errorId: "errmsg7",
                required: true,
                message: messages.city,
                maxLength: 20
            },
            {
                id: "str_state",
                errorId: "errmsg8",
                required: true,
                message: messages.state,
                maxLength: 30
            },
            {
                id: "str_country",
                errorId: "errmsg9",
                required: true,
                message: messages.country,
                maxLength: 35
            },
            {
                id: "str_comment",
                errorId: "errmsg10",
                required: true,
                message: messages.comment,
                maxLength: 150
            },
            {
                id: "str_cntactp",
                errorId: "errmsg11",
                required: false,
                maxLength: 35
            },
            {
                id: "answer",
                errorId: "errmsg12",
                required: true,
                message: messages.captcha,
                digitsOnly: true
            }
        ];

        const touchedFields = new Set();
        // =========================================
        // Show Validation Error
        // =========================================
        function showError(field, message) {
            const input = document.getElementById(field.id);
            const error = document.getElementById(field.errorId);
            if (!input || !error) return;
            error.textContent = message;
            input.setAttribute("aria-invalid", "true");
        }

        // =========================================
        // Clear Validation Error
        // =========================================

        function clearError(field) {
            const input = document.getElementById(field.id);
            const error = document.getElementById(field.errorId);
            if (!input || !error) return;
            error.textContent = "";
            input.setAttribute("aria-invalid", "false");
        }

        // =========================================
        // Validate Individual Field
        // =========================================

        function validateField(field) {
            const input = document.getElementById(field.id);
            if (!input) return true;
            const value = input.value.trim();
            if (field.required && value === "") {
                showError(field, field.message);
                return false;
            }
            if (!value) {
                clearError(field);
                return true;
            }
            if (field.validate && !field.validate(value)) {
                showError(field, field.invalidMessage);
                return false;
            }
            clearError(field);
            return true;
        }

        // =========================================
        // Initialize All Fields
        // =========================================

        fields.forEach(function (field) {
            const input = document.getElementById(field.id);
            if (!input) return;
            if (field.maxLength) {
                input.maxLength = field.maxLength;
            }
            // Validate when leaving the field
            input.addEventListener("blur", function () {
                touchedFields.add(field.id);
                validateField(field);

            });

            // Revalidate while typing after first blur
            input.addEventListener("input", function () {
                if (field.digitsOnly) {
                    this.value = this.value.replace(/\D/g, "");
                }
                if (touchedFields.has(field.id)) {
                    validateField(field);
                }
            });

        });

        // =========================================
        // Form Submission Validation
        // =========================================

        form.addEventListener("submit", function (event) {

            let isValid = true;
            let firstInvalidField = null;
            fields.forEach(function (field) {
                touchedFields.add(field.id);
                const valid = validateField(field);
                if (!valid) {
                    isValid = false;
                    if (!firstInvalidField) {
                        firstInvalidField = document.getElementById(field.id);
                    }
                }
            });

            if (!isValid) {
                event.preventDefault();
                if (firstInvalidField) {
                    firstInvalidField.focus();
                }
                return;
            }

            if (!confirm(messages.confirm)) {
                event.preventDefault();
            }
        });
    });
})();
