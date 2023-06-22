const IsValidFile = 
    async (formData) => {
        const response = fetch("/api/document/isValidFile", {
            method: "POST",
            body: formData,
        });

        return response;
    }

const GetAvailableModules =
    async (file) => {
        const formData = new FormData();
        formData.append("file", file)
        const response = fetch('/api/document/available',
            {
                method: 'POST',
                body: formData,
            });

        return response.then((res) => res.json());
    }

const PostFileAndWeights =
    async ({ weights, file }) => {

        const formData = new FormData()
        formData.set("file", file)
        formData.set("moduleWeights", JSON.stringify(weights))

        const response = fetch('/api/document', { method: 'POST', body: formData });

        const data = response.then(async (res) => {
            if (res.ok) {
                return res.json()
            }
            else { 
                let err_text = await res.text()
                throw new Error(err_text)
            }
        });
           

        return data;

    }

const DocumentClient = {
    IsValidFile: IsValidFile,
    GetAvailableModules: GetAvailableModules,
    PostFileAndWeights: PostFileAndWeights
}

export default DocumentClient;