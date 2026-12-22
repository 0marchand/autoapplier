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

  // 32-bit FNV-1a, but over whole UTF-16 code units, not bytes as in the standard: simpler,
  // and only TextHash.cs on the server has to match. Change both together, or every posting
  // is a mismatch.
  hash(text) {
    let hash = 0x811c9dc5;
    for (let i = 0; i < text.length; i++) {
      // Math.imul multiplies in 32 bits; * would lose the low bits.
      hash = Math.imul(hash ^ text.charCodeAt(i), 0x01000193);
    }
    // >>> 0 makes the signed result unsigned.
    return (hash >>> 0).toString(16).padStart(8, "0");
  },
};
