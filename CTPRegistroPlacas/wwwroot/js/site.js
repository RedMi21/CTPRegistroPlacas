// Sidebar toggle
document.addEventListener("DOMContentLoaded", function() {
  var sidebarToggle = document.getElementById("sidebarToggle");
  if (sidebarToggle) {
    sidebarToggle.addEventListener("click", function(e) {
      e.preventDefault();
      document.getElementById("sidebar-wrapper").classList.toggle("collapsed");
    });
  }
});
