$(function () {
    $('.data-table').DataTable({
        responsive: true,
        pageLength: 25,
        dom: 'Bfrtip',
        buttons: ['excelHtml5']
    });
});
