
const IsValidFile = 
    async (formData) => {
        const response = fetch("/api/document/isValidFile", {
            method: "POST",
            body: formData,
        });

        return response;
    }

const GetAvailableModules =
    async () => {
        const response = fetch('/api/module', { method: 'GET' });

        return response.then((res) => res.json());
    }

const PostFileAndWeights =
    async ({ weights, file }) => {

        const formData = new FormData()
        formData.set("file", file)
        formData.set("moduleWeights", JSON.stringify(weights))
        console.log(formData)
        const response = fetch('/api/document', { method: 'POST', body: formData });

        const data = response.then((res) => {
            if (res.ok)
                res.json()
            else
                throw new Error(res.statusText)
        });

            /*let subModules = data['subModules']
            let res = [];

            for (const a of subModules) {
                if (a['response'] !== null)
                    res.append(parse(a['response']))
            }*/

        return data;

    }

const DocumentClient = {
    IsValidFile: IsValidFile,
    GetAvailableModules: GetAvailableModules,
    PostFileAndWeights: PostFileAndWeights
}

export default DocumentClient;