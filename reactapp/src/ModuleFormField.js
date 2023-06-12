import { useEffect, useState } from "react"

const ModuleFormField = (props) => {

    const [module, setModule] = useState([]);

    useEffect(() => {
        setModule(props.module)
    }, [props]);


    return (
        <div key={module.name} className="module-container">
          <input type="checkbox" id={module.name} name={module.name} value={module.name} className="round-checkbox"/>
          <label htmlFor={module.name} className="module-label">{module.name}</label>
          <input type="number" id={module.name + '-value'} name={module.name + '-value'} className="module-input"></input>
        </div>
    );
}

export default ModuleFormField