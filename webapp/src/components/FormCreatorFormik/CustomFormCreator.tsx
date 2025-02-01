import React, { forwardRef, useImperativeHandle, useRef } from "react";
import { Formik, Form, Field, ErrorMessage } from "formik";
import * as Yup from "yup";
import "bootstrap/dist/css/bootstrap.min.css";

// Define form fields structure
interface FormField {
    name: string;
    label: string;
    type: string;
    options?: { label: string; value: string }[]; // For select, radio, checkbox, multi-select
    colSize?: string; // Bootstrap column size (e.g., "col-md-6", "col-md-4")
}

// Define form props
interface CustomFormProps {
    fields: FormField[];
    initialValues: Record<string, any>;
    validationSchema: Yup.ObjectSchema<any>;
    onSubmit: (values: Record<string, any>) => void;
}

// Define ref methods
export interface CustomFormRef {
    submitForm: () => void;
    resetForm: () => void;
    getFormValues: () => Record<string, any>; // return type for the form values
}


const CustomFormCreator = forwardRef<CustomFormRef, CustomFormProps>(
    ({ fields, initialValues, validationSchema, onSubmit }, ref) => {
        const formikRef = useRef<any>(null);
        const fileInputRefs = useRef<{ [key: string]: HTMLInputElement | null }>({});

        useImperativeHandle(ref, () => ({
            submitForm: () => {
                if (formikRef.current) {
                    formikRef.current.submitForm();
                }
            },
            resetForm: () => {
                if (formikRef.current) {
                    formikRef.current.resetForm();
                    // Clear file input manually
                    Object.values(fileInputRefs.current).forEach((input) => {
                        if (input) input.value = "";
                    });
                }
            },
            getFormValues: () => {
                debugger
                if (formikRef.current) {
                    return formikRef.current.values;
                }
                return {};
            },
        }));

        return (
            <Formik
                innerRef={formikRef}
                initialValues={initialValues}
                validationSchema={validationSchema}
                onSubmit={onSubmit}
            >
                {({ errors, touched, setFieldValue }) => (
                    <Form className="container mt-4">
                        <div className="row">
                            {fields.map((field) => (
                                <div key={field.name} className={`mb-3 ${field.colSize || "col-md-6"}`}>
                                    <label htmlFor={field.name} className="form-label">
                                        {field.label}
                                    </label>

                                    {["text", "email", "password", "number", "date", "time"].includes(field.type) ? (
                                        <Field type={field.type} name={field.name} id={field.name} className="form-control" />
                                    ) : field.type === "textarea" ? (
                                        <Field as="textarea" name={field.name} id={field.name} className="form-control" />
                                    ) : field.type === "select" ? (
                                        <Field as="select" name={field.name} id={field.name} className="form-select">
                                            {field.options?.map((option) => (
                                                <option key={option.value} value={option.value}>
                                                    {option.label}
                                                </option>
                                            ))}
                                        </Field>
                                    ) : field.type === "multiselect" ? (
                                        <select
                                            multiple
                                            id={field.name}
                                            name={field.name}
                                            className="form-select"
                                            onChange={(event) => {
                                                const selectedValues = Array.from(event.target.selectedOptions, (option) => option.value);
                                                setFieldValue(field.name, selectedValues);
                                            }}
                                        >
                                            {field.options?.map((option) => (
                                                <option key={option.value} value={option.value}>
                                                    {option.label}
                                                </option>
                                            ))}
                                        </select>
                                    ) : field.type === "checkbox" ? (
                                        field.options?.map((option) => (
                                            <div className="form-check" key={option.value}>
                                                <Field type="checkbox" name={field.name} value={option.value} id={`${field.name}_${option.value}`} className="form-check-input" />
                                                <label className="form-check-label" htmlFor={`${field.name}_${option.value}`}>
                                                    {option.label}
                                                </label>
                                            </div>
                                        ))
                                    ) : field.type === "radio" ? (
                                        field.options?.map((option) => (
                                            <div className="form-check" key={option.value}>
                                                <Field type="radio" name={field.name} value={option.value} id={`${field.name}_${option.value}`} className="form-check-input" />
                                                <label className="form-check-label" htmlFor={`${field.name}_${option.value}`}>
                                                    {option.label}
                                                </label>
                                            </div>
                                        ))
                                    ) : field.type === "file" ? (
                                        <input
                                            type="file"
                                            id={field.name}
                                            name={field.name}
                                            className="form-control"
                                            ref={(el) => (fileInputRefs.current[field.name] = el)}
                                            onChange={(event) => {
                                                if (event.currentTarget.files) {
                                                    setFieldValue(field.name, event.currentTarget.files[0]);
                                                }
                                            }}
                                        />
                                    ) : null}

                                    <ErrorMessage name={field.name} render={(msg) => <div className="text-danger">{msg}</div>} />
                                </div>
                            ))}
                        </div>
                        {/* <button type="submit" className="btn btn-primary">Submite</button> */}
                    </Form>
                )}
            </Formik>
        );
    }
);

export default CustomFormCreator;

