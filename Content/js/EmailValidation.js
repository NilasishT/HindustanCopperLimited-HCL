(function () {
    "use strict";

    function initializeEmailValidation() {

        const forms = document.querySelectorAll(".js-email-validation");

        forms.forEach(function (form) {

            const emailInput = form.querySelector('input[type="email"]');
            const errorMessage = form.querySelector(".email-validation-error");

            if (!emailInput || !errorMessage) {
                return;
            }

            let touched = false;

            const language = form.getAttribute("data-validation-language") || "en";

            const messages = {
                en: {
                    required: "Please enter your email address.",
                    invalid: "Please enter a valid email address, for example name@example.com."
                },
                hi: {
                    required: "कृपया अपना ई-मेल पता दर्ज करें।",
                    invalid: "कृपया सही ई-मेल पता दर्ज करें, जैसे name@example.com।"
                }
            };

            const message = messages[language] || messages.en;

            function validateEmail() {

                const value = emailInput.value.trim();

                emailInput.value = value;

                if (value === "") {
                    showError(message.required);
                    return false;
                }

                if (!emailInput.validity.valid) {
                    showError(message.invalid);
                    return false;
                }

                clearError();
                return true;
            }

            function showError(text) {
                errorMessage.textContent = text;
                emailInput.setAttribute("aria-invalid", "true");
            }

            function clearError() {
                errorMessage.textContent = "";
                emailInput.removeAttribute("aria-invalid");
            }

            // Validate when the user leaves the email field.
            emailInput.addEventListener("blur", function () {
                touched = true;
                validateEmail();
            });

            // Once the field has been touched, update validation as the user types.
            emailInput.addEventListener("input", function () {
                if (touched) {
                    validateEmail();
                }
            });

            // Prevent submission if the email address is invalid.
            form.addEventListener("submit", function (event) {
                touched = true;

                if (!validateEmail()) {
                    event.preventDefault();
                    emailInput.focus();
                }
            });

        });
    }

    if (document.readyState === "loading") {
        document.addEventListener("DOMContentLoaded", initializeEmailValidation);
    } else {
        initializeEmailValidation();
    }

})();