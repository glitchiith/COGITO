mergeInto(LibraryManager.library, {
  SubmitScoreToWebsite: function (score) {
    window.parent.postMessage(
      {
        type: "unity-score-submit",
        score: score
      },
      window.location.origin
    );
  }
});