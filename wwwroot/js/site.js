// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.

$(document).ready(function() {
    // Auto-hide alerts après 5 secondes
    setTimeout(function() {
        $('.alert').fadeOut('slow');
    }, 5000);

    // Confirmation avant suppression
    $('form[action*="Delete"]').submit(function(e) {
        return confirm('Êtes-vous sûr de vouloir supprimer cet élément ?');
    });

    // Activer les tooltips Bootstrap
    var tooltipTriggerList = [].slice.call(document.querySelectorAll('[data-bs-toggle="tooltip"]'));
    var tooltipList = tooltipTriggerList.map(function (tooltipTriggerEl) {
        return new bootstrap.Tooltip(tooltipTriggerEl);
    });

    // Highlight du lien actif dans la navigation
    var currentPath = window.location.pathname;
    $('.navbar-nav .nav-link').each(function() {
        var linkPath = $(this).attr('href');
        if (currentPath.indexOf(linkPath) === 0 && linkPath !== '/') {
            $(this).addClass('active');
        }
    });

    // Recherche en temps réel (debounce)
    var searchTimeout;
    $('input[name="searchString"]').on('input', function() {
        clearTimeout(searchTimeout);
        var form = $(this).closest('form');
        searchTimeout = setTimeout(function() {
            // Auto-submit après 500ms d'inactivité
            // form.submit();
        }, 500);
    });

    // Format des dates en français
    $('.date-locale').each(function() {
        var date = new Date($(this).text());
        $(this).text(date.toLocaleDateString('fr-FR'));
    });

    // Confirmation personnalisée pour actions critiques
    $('.btn-danger[data-confirm]').click(function(e) {
        var message = $(this).data('confirm') || 'Êtes-vous sûr ?';
        if (!confirm(message)) {
            e.preventDefault();
            return false;
        }
    });

    // Animation des progress bars
    $('.progress-bar').each(function() {
        var width = $(this).attr('aria-valuenow');
        $(this).css('width', '0%');
        $(this).animate({
            width: width + '%'
        }, 1000);
    });

    // Gestion des checkboxes pour marquer comme terminé
    $('.toggle-terminee').on('change', function() {
        var checkbox = $(this);
        var row = checkbox.closest('tr');

        if (checkbox.is(':checked')) {
            row.addClass('table-success');
            row.find('strong').addClass('text-decoration-line-through text-muted');
        } else {
            row.removeClass('table-success');
            row.find('strong').removeClass('text-decoration-line-through text-muted');
        }
    });

    // Validation client personnalisée pour les dates
    $('input[type="date"][name="DateFinPrevue"]').on('change', function() {
        var dateDebut = new Date($('input[name="DateDebut"]').val());
        var dateFin = new Date($(this).val());

        if (dateFin < dateDebut) {
            alert('La date de fin doit être postérieure à la date de début');
            $(this).val('');
        }
    });

    // Auto-focus sur le premier champ de formulaire
    $('form input:text:visible:first').focus();

    // Compteur de caractères pour les textareas
    $('textarea[maxlength]').each(function() {
        var maxLength = $(this).attr('maxlength');
        var currentLength = $(this).val().length;
        var counter = $('<small class="form-text text-muted counter"></small>');
        counter.text(currentLength + ' / ' + maxLength + ' caractères');
        $(this).after(counter);

        $(this).on('input', function() {
            var currentLength = $(this).val().length;
            $(this).next('.counter').text(currentLength + ' / ' + maxLength + ' caractères');
        });
    });

    // Preview d'image pour PhotoUrl
    $('input[name="PhotoUrl"]').on('change', function() {
        var url = $(this).val();
        if (url) {
            var preview = $(this).closest('.card-body').find('img, .rounded-circle');
            if (preview.length && preview.is('img')) {
                preview.attr('src', url);
            }
        }
    });

    // Smooth scroll pour les ancres
    $('a[href^="#"]').on('click', function(e) {
        var target = $(this.getAttribute('href'));
        if (target.length) {
            e.preventDefault();
            $('html, body').stop().animate({
                scrollTop: target.offset().top - 100
            }, 500);
        }
    });
});

// Fonction utilitaire pour formater les nombres
function formatNumber(num) {
    return num.toString().replace(/\B(?=(\d{3})+(?!\d))/g, " ");
}

// Fonction utilitaire pour formater la monnaie
function formatCurrency(amount) {
    return new Intl.NumberFormat('fr-MA', {
        style: 'currency',
        currency: 'MAD'
    }).format(amount);
}