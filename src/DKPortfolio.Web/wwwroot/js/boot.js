// Runs synchronously in <head>: lets CSS know JS is available (so reveal-on-scroll styles
// only apply when they can actually be revealed). If site.js never loads, show everything.
(function () {
  var d = document.documentElement;
  d.classList.add('js');
  window.__dkFail = setTimeout(function () { d.classList.add('reveal-all'); }, 3000);
})();
