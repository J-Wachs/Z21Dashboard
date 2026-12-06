window.reportPrint = {
    printElement: function (element, reportUnavailable, printInProgress) {
        if (!element || !element.isConnected) {
            return reportUnavailable;
        }
        if (document.body.classList.contains("report-print-active")) {
            return printInProgress;
        }

        const container = document.createElement("div");
        container.className = "report-print-root";
        container.appendChild(element.cloneNode(true));

        function cleanup() {
            window.removeEventListener("afterprint", cleanup);
            container.remove();
            document.body.classList.remove("report-print-active");
        }

        document.body.appendChild(container);
        document.body.classList.add("report-print-active");
        window.addEventListener("afterprint", cleanup);

        try {
            window.print();
        } catch (error) {
            cleanup();
            throw error;
        }
        return null;
    }
};
