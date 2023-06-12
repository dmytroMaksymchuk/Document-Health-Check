const DocumentClient = () => {

    let docType = ""

    const setDocType = (type) => {
        docType = type
    }

    const getDocType = 
        async (formData) => {

            const response = fetch("/api/document/available", {
                method: "POST",
                body: formData,
            });

            return response;
        }

    return {
        getDocType: getDocType
    }
}

export default DocumentClient;