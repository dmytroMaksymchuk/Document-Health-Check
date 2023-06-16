const DocumentClient = () => {

    const isValidFile = 
        async (formData) => {

            const response = fetch("/api/document/isValidFile", {
                method: "POST",
                body: formData,
            });

            return response;
        }

    return {
        isValidFile: isValidFile
    }
}

export default DocumentClient;