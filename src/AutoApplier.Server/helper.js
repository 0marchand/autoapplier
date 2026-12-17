window.__ingest = {
  // Returns an array, not a JSON string: javascript_tool cuts a returned string at about
  // 1,000 characters, but returns an array whole.
  listCards() {
    const prefix = "job-card-component-ref-";
    const cards = document.querySelectorAll(`[componentkey^="${prefix}"]`);
    if (cards.length === 0) throw new Error("anchor_missing: no job cards on the page");

    return [...cards].map(card => {
      const [title, company] = card.querySelectorAll("p");
      return {
        jobId: card.getAttribute("componentkey").slice(prefix.length),
        // The visible title. The screen-reader copy beside it ("… (Verified job)") is never read.
        title: title.querySelector('[aria-hidden="true"]').textContent.trim(),
        company: company.textContent.trim(),
      };
    });
  },
};
