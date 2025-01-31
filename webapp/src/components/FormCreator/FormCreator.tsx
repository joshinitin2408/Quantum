import React from 'react';
import { useForm, SubmitHandler } from 'react-hook-form';

interface FormField {
    name: string;
    label: string;
    type: string;
    validation?: object;
    css?: string;
    placeholder?: string;
    defaultValue?: string;
    value?: string;
    options?: string[]; // Options for select or radio buttons
}

interface FormCreatorProps {
    fields: FormField[];
    onSubmit: SubmitHandler<any>;
}

const FormCreator: React.FC<FormCreatorProps> = ({ fields, onSubmit }) => {
    const {
        register,
        handleSubmit,
        formState: { errors },
    } = useForm();

    return (
        <form onSubmit={handleSubmit(onSubmit)} className="p-4 row">
            {fields.map(
                ({ name, label, type, validation, css, placeholder, defaultValue, value, options }) => (
                    <div key={name} className={`mb-3 ${css || 'col-12'}`}>
                        <label htmlFor={name} className="form-label">
                            {label}
                        </label>

                        {/* Text, Email, Password Fields */}
                        {(type === 'text' || type === 'email' || type === 'password') && (
                            <input
                                id={name}
                                type={type}
                                className="form-control"
                                placeholder={placeholder}
                                defaultValue={defaultValue}
                                value={value}
                                {...register(name, validation)}
                            />
                        )}

                        {/* Textarea Field */}
                        {type === 'textarea' && (
                            <textarea
                                id={name}
                                className="form-control"
                                placeholder={placeholder}
                                defaultValue={defaultValue}
                                value={value}
                                {...register(name, validation)}
                            />
                        )}

                        {/* Select Field */}
                        {type === 'select' && options && (
                            <select
                                id={name}
                                className="form-control"
                                defaultValue={defaultValue}
                                value={value}
                                {...register(name, validation)}
                            >
                                {options.map((option, index) => (
                                    <option key={index} value={option}>
                                        {option}
                                    </option>
                                ))}
                            </select>
                        )}

                        {/* Radio Button Fields */}
                        {type === 'radio' && options && (
                            <div className="form-check">
                                {options.map((option, index) => (
                                    <div key={index}>
                                        <input
                                            id={`${name}-${option}`}
                                            type="radio"
                                            className="form-check-input"
                                            value={option}
                                            {...register(name, validation)}
                                        />
                                        <label htmlFor={`${name}-${option}`} className="form-check-label">
                                            {option}
                                        </label>
                                    </div>
                                ))}
                            </div>
                        )}

                        {/* Checkbox Field */}
                        {type === 'checkbox' && (
                            <input
                                type="checkbox"
                                className="form-check-input"
                                value={value}
                                {...register(name, validation)}
                            />
                        )}

                        {errors[name] && <p className="text-danger">{(errors[name] as any).message}</p>}
                    </div>
                )
            )}
            <button type="submit" className="btn btn-primary">
                Submit
            </button>
        </form>
    );
};

export default FormCreator;
