// Draws a small chart once the page loads. Chart comes from the CDN script tag.
$(function () {
  var ctx = document.getElementById('done-chart');
  new Chart(ctx, {
    type: 'doughnut',
    data: { labels: ['Done', 'Open'], datasets: [{ data: [3, 5] }] }
  });
});
