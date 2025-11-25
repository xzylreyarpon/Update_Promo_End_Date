$(document).ready(function () {
    /// <summary>
    /// Initial Page Load
    /// </summary>

    var login = new Login();
    login.ClearFields();
    login.InitializeComponents();
});

function Login() {
    /// <summary>
    /// Login Class Function
    /// </summary>

    this.InitializeComponents = function () {
        /// <summary>
        /// Initialize All JavaScript Events in Login Page
        /// </summary>

        $('#txtUsername').focus();

        $('#txtUsername').onEnter(function () {
            $('#txtPassword').focus();
        });

        $('#txtPassword').onEnter(function () {
            $('#btnLogin').click();
        });

        $('#txtPassword').keypress(function (e) {
            var s = String.fromCharCode(e.which);
            if ((s.toUpperCase() === s && s.toLowerCase() !== s && !e.shiftKey) || (s.toUpperCase() !== s && s.toLowerCase() === s && e.shiftKey)) {
                $('#txtPassword').closest('.form-group').addClass('caps-on');
            } else if ((s.toLowerCase() === s && s.toUpperCase() !== s && !e.shiftKey) || (s.toLowerCase() !== s && s.toUpperCase() === s && e.shiftKey)) {
                $('#txtPassword').closest('.form-group').removeClass('caps-on');
            }
        });

        $('#txtPassword').blur(function () {
            $('#txtPassword').closest('.form-group').removeClass('caps-on');
        });

        //$('#btnLogin').unbind().click(function () {
        //    var login = new Login();
        //    var username = $('#txtUsername').val();
        //    var password = $('#txtPassword').val();

        //    login.GetUserCredentials(username, password);
        //});
        $('#btnLogin').unbind().click(() => {
            const username = $('#txtUsername').val();
            const password = $('#txtPassword').val();
            this.GetUserCredentials(username, password);
        });

    }

    this.CheckLoginFields = function () {
        DeleteCookie('Update_Promo_End_Date_Token');
        var login = new Login();
        var username = getParameterByName('userId');
        var password = getParameterByName('password');

        login.GetUserCredentials(username, password);
    }

    this.GetUserCredentials = function (username, password) {
        if (username === '' && password === '') {
            MaterialNotify('Please fill in fields', 'warning');
        } else if (username === '') {
            MaterialNotify('Please input username', 'warning');
        } else if (password === '') {
            MaterialNotify('Please input password', 'warning');
        } else {

            ('show');

            $.ajax({
                url: '../Login/CheckUserCredentials',
                type: 'POST',
                data: { username: username, password: password },
                success: function (response) {
                    if (response.Status === 1) {
                        console.log("Response:", response);
                        if (response.RedirectUrl) {
                            window.location.href = response.RedirectUrl;
                        } else {
                            window.location.href = '/UPED';
                        }
                    } else {
                        MaterialNotify(response.Message, 'warning');
                        ToggleLoading('hide');
                    }
                },
                error: function (xhr, status, error) {
                    MaterialNotify('An error occurred during login. Please try again.', 'error');
                    console.error('AJAX Error:', error);
                    ToggleLoading('hide');
                }
            });
        }
    }

    this.ClearFields = function () {
        /// <summary>
        /// Clear All Text Fields in Login Page
        /// </summary>

        $('#txtUsername').val('');
        $('#txtPassword').val('');
    }
}

function getParameterByName(name, url) {
    if (!url) url = window.location.href;
    name = name.replace(/[\[\]]/g, "\\$&");

    var regex = new RegExp("[?&]" + name + "(=([^&#]*)|&|#|$)");
    var results = regex.exec(url);

    if (!results) return null;
    if (!results[2]) return '';
    return decodeURIComponent(results[2].replace(/\+/g, " "));
}