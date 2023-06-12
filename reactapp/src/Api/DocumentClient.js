const DocumentClient = () => {

    const checkFileExtension = 
        async (formData) => {

            const response = fetch("/api/document/checkFileExtension", {
                method: "POST",
                body: formData,
            });

            return response;
        }

    return {
        checkFileExtension: checkFileExtension
    }
}

export default DocumentClient;