$(document).ready(function () {
    $('.sidebar-menu[data-page-title="' + document.title + '"]').addClass('active');
    $('.sidebar-submenu[data-page-title="' + document.title + '"]').addClass('active');

    $('.list-group .list-group-item').unbind().click(function () {
        $(this).closest('.list-group').find('.list-group-item').removeClass('active');
        $(this).addClass('active');
    });

    $('.numbers-only').keypress(function (e) {
        var verified = (e.which == 8 || e.which == undefined || e.which == 0) ? null : String.fromCharCode(e.which).match(/[^0-9\.]/);
        if (verified) { e.preventDefault(); }
    });

    $('.alpha-only').keypress(function (e) {
        var verified = (e.which == 8 || e.which == undefined || e.which == 0) ? null : String.fromCharCode(e.which).match(/[^A-Za-z_\s]/);
        if (verified) { e.preventDefault(); }
    });

    $("#btnLogout").click(function () {
        MaterialConfirm({
            message: "Are you sure you want to log out?",
            okButtonText: '<i class="fa fa-sign-out" aria-hidden="true"></i> Logout'
        }).done(function () {
            sessionStorage.clear();
            localStorage.clear();
            window.location = '../Login/Logout';
        });
    });

    //$('#btnLogout').click(function () {
    //    window.location = '../Login/Logout';
    //})
});

//function SetCookie(cname, cvalue, exdays) {
//    var d = new Date();
//    d.setTime(d.getTime() + (exdays * 24 * 60 * 60 * 1000));
//    var expires = "expires=" + d.toUTCString();
//    document.cookie = cname + "=" + cvalue + ";" + expires + ";path=/";
//}
function SetCookie(cname, cvalue, exdays) {
    var d = new Date();
    d.setTime(d.getTime() + (exdays * 24 * 60 * 60 * 1000));
    var expires = "expires=" + d.toUTCString();

    // Add secure and SameSite if applicable
    var secure = window.location.protocol === 'https:' ? ";Secure" : "";
    document.cookie = cname + "=" + cvalue + ";" + expires + ";path=/;SameSite=Lax" + secure;
}


function GetCookie(cname) {
    var name = cname + "=";
    var ca = document.cookie.split(';');
    for (var i = 0; i < ca.length; i++) {
        var c = ca[i];
        while (c.charAt(0) == ' ') {
            c = c.substring(1);
        }
        if (c.indexOf(name) == 0) {
            return c.substring(name.length, c.length);
        }
    }
    return "";
}

function CheckCookie() {
    var user = getCookie("username");
    if (user != "") {
        alert("Welcome again " + user);
    } else {
        user = prompt("Please enter your name:", "");
        if (user != "" && user != null) {
            setCookie("username", user, 365);
        }
    }
}

var DeleteCookie = function (cname) {
    document.cookie = cname + '=;expires=Thu, 01 Jan 1970 00:00:01 GMT;';
};

function ToggleLoading() {
    if ($('.loader-bg, .loader-wrapper').length === 0) {
        $('body').prepend('<div class="loader-bg"></div><div class="loader-wrapper"><div class="loader"></div ></div >');
        setTimeout(function () {
            $('.loader-wrapper, .loader-bg').addClass('show');
        }, 10);

        return 'Loading...';
    } else {
        $('.loader-wrapper, .loader-bg').removeClass('show');
        setTimeout(function () {
            $('.loader-wrapper, .loader-bg').remove();
        }, 200);

        return 'Loading has ended';
    }
}

// Plugins
(function ($) {
    // On Enter function
    $.fn.onEnter = function (func) {
        this.bind('keypress', function (e) {
            if (e.keyCode == 13) func.apply(this, [e]);
        });
        return this;
    }

    // Dynamic Modal
    $.fn.DynamicModal = function (options) {

        // Default variable values
        var settings = $.extend({
            title: 'Dynamic Modal',
            size: 'medium',
            content: 'Sample Content',
            okButtonId: ''
        }, options);


        /* Generates the html content using the value of settings.content
        ------------------------------------------------------------*/

        /*----------------------------------------------------------*/


        // Adds the corresponding attributes into the element
        $(this).attr({
            'role': 'dialog',
            'tabindex': '-1',
            'class': 'modal fade'
        });


        /* Inserts the dynamic html content into the main element
        -------------------------------------------------------*/
        if (settings.size === 'small') {
            var htmlString = '<div class="modal-dialog  modal-sm" role="document">';
        } else if (settings.size === 'medium') {
            var htmlString = '<div class="modal-dialog  modal-md" role="document">';
        } else if (settings.size === 'large') {
            var htmlString = '<div class="modal-dialog  modal-lg" role="document">';
        } else {
            var htmlString = '<div class="modal-dialog  modal-md" role="document">';
        }

        htmlString += '<div class="modal-content">';
        htmlString += '<div class="modal-header">';
        htmlString += '<h5 class="modal-title" id="exampleModalLabel">' + settings.title + '</h5>';
        htmlString += '<button type="button" class="close" data-dismiss="modal" aria-label="Close">';
        htmlString += '<span aria-hidden="true">&times;</span>';
        htmlString += '</button>';
        htmlString += '</div>';
        htmlString += '<div class="modal-body">' + settings.content;
        htmlString += '</div>';
        htmlString += '<div class="modal-footer">';
        htmlString += '<button type="button" class="btn btn-secondary" data-dismiss="modal">Close</button>';
        htmlString += '<button type="button" id="' + settings.okButtonId + '" class="btn btn-primary">Save changes</button>';
        htmlString += '</div>';
        htmlString += '</div>';
        htmlString += '</div>';
        htmlString += '</div>';

        $(this).html(htmlString);
        /*-----------------------------------------------------*/

        return this;
    }
})(jQuery);