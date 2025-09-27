$(document).ready(function() {
    $('#filterBtn').click(function() {
        var minPrice = parseInt($('#minPrice').val()) || 0;
        var maxPrice = parseInt($('#maxPrice').val()) || Infinity;

        $('#productList li').each(function() {
            var price = parseInt($(this).data('price'));
            if (price >= minPrice && price <= maxPrice) {
                $(this).removeClass('hidden');
            } else {
                $(this).addClass('hidden');
            }
        });
    });
});
