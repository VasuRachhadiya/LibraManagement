// LibraManagement UI helpers: Theme toggle, View switcher, Modals
(function () {
  var THEME_KEY = 'libramanagement-theme';
  var VIEW_KEY = 'libramanagement-books-view';

  function applyTheme(theme) {
    if (theme === 'dark') {
      document.body.classList.add('theme-dark');
    } else {
      document.body.classList.remove('theme-dark');
    }
    var icon = document.getElementById('themeToggleIcon');
    var label = document.getElementById('themeToggleLabel');
    if (icon) {
      icon.textContent = theme === 'dark' ? '☀' : '☾';
    }
    if (label) {
      label.textContent = theme === 'dark' ? 'Light' : 'Dark';
    }
  }

  document.addEventListener('DOMContentLoaded', function () {
    // 1. Theme initialization
    var savedTheme = localStorage.getItem(THEME_KEY) || 'light';
    applyTheme(savedTheme);

    var themeBtn = document.getElementById('themeToggleBtn');
    if (themeBtn) {
      themeBtn.addEventListener('click', function () {
        var next = document.body.classList.contains('theme-dark') ? 'light' : 'dark';
        localStorage.setItem(THEME_KEY, next);
        applyTheme(next);
      });
    }

    // 2. Books Grid / Table View Toggle
    var gridContainer = document.getElementById('booksGridView');
    var tableContainer = document.getElementById('booksTableView');
    var btnGrid = document.getElementById('btnGridView');
    var btnTable = document.getElementById('btnTableView');

    function setBooksView(mode) {
      if (!gridContainer || !tableContainer) return;
      if (mode === 'table') {
        gridContainer.classList.add('d-none');
        tableContainer.classList.remove('d-none');
        if (btnGrid) btnGrid.classList.remove('active');
        if (btnTable) btnTable.classList.add('active');
      } else {
        gridContainer.classList.remove('d-none');
        tableContainer.classList.add('d-none');
        if (btnGrid) btnGrid.classList.add('active');
        if (btnTable) btnTable.classList.remove('active');
      }
      localStorage.setItem(VIEW_KEY, mode);
    }

    if (gridContainer && tableContainer) {
      var savedView = localStorage.getItem(VIEW_KEY) || 'grid';
      setBooksView(savedView);

      if (btnGrid) btnGrid.addEventListener('click', function () { setBooksView('grid'); });
      if (btnTable) btnTable.addEventListener('click', function () { setBooksView('table'); });
    }

    // 3. Quick Borrow Modal binding
    if (window.jQuery) {
      $('#quickBorrowModal').on('show.bs.modal', function (event) {
        var button = $(event.relatedTarget);
        var bookId = button.data('book-id');
        var bookTitle = button.data('book-title');
        var modal = $(this);
        modal.find('#quickBorrowBookId').val(bookId);
        modal.find('#quickBorrowBookTitle').text(bookTitle || 'Selected Book');
      });

      // 4. Global Delete Confirmation Modal
      var pendingDeleteForm = null;
      $(document).on('click', '.js-confirm-delete', function (e) {
        e.preventDefault();
        pendingDeleteForm = $(this).closest('form');
        var message = $(this).data('confirm-message') || 'Are you sure you want to delete this item?';
        $('#globalConfirmMessage').text(message);
        $('#globalConfirmModal').modal('show');
      });

      $('#globalConfirmProceedBtn').on('click', function () {
        if (pendingDeleteForm) {
          pendingDeleteForm.submit();
        }
      });
    }
  });
})();
